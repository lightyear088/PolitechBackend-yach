using ClosedXML.Excel;
using PolitechBackend.Models.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace PolitechBackend.Services
{
    public class ScheduleParserService
    {
        private static readonly string[] Ranks = { "ст. пр.", "ст. преподаватель", "доц.", "асс.", "ассистент", "преподаватель", "тренер-преподаватель", "проф." };
        private static readonly Regex FioRegex = new Regex(@"[А-ЯЁ][а-яё]+(?:\s+[А-ЯЁ]\.[А-ЯЁ]\.)");
        private static readonly Regex CabRegex = new Regex(@"\d{1,4}\s*(?:к\.\s*\S+|гл\.?|гл\.к\.\S+|к\.\S+)");
        private const int HeaderRow = 3;

        public ScheduleParserService()
        {
        }
        public Root Parse(string filePath)
        {
            var workbook = new XLWorkbook(filePath);
            var sheet = workbook.Worksheet(1);

            Preprocess(sheet);

            var root = new Root();

            var colNames = Enumerable.Range(1, sheet.LastColumnUsed().ColumnNumber())
                .Select((c, idx) => new { Value = sheet.Cell(HeaderRow, c).GetString(), Index = idx + 1 })
                .Select(x => string.IsNullOrEmpty(x.Value) ? $"Unnamed_{x.Index}" : x.Value)
                .ToList();

            int colDay = colNames.IndexOf("Дни") + 1;
            int colTime = colNames.IndexOf("Группы Часы") + 1;

            var groups = colNames
                .Select((name, idx) => new { Name = name, Index = idx + 1 })
                .Where(x => !x.Name.StartsWith("Unnamed") && x.Name != "Дни" && x.Name != "Группы Часы")
                .ToList();

            foreach (var g in groups)
                root.Groups[g.Name] = new GroupSchedule();

            int lastRow = sheet.LastRowUsed().RowNumber();
            string currentDay = "";
            int row = HeaderRow + 1;

            while (row <= lastRow)
            {
                string rawDay = sheet.Cell(row, colDay).GetString();
                if (!string.IsNullOrEmpty(rawDay))
                {
                    currentDay = NormalizeDay(rawDay);
                    foreach (var g in groups)
                    {
                        if (!root.Groups[g.Name].ContainsKey(currentDay))
                            root.Groups[g.Name][currentDay] = new List<WeekSchedule>
                                { new WeekSchedule { NumberWeek = "1" }, new WeekSchedule { NumberWeek = "2" } };
                    }
                }

                string time = sheet.Cell(row, colTime).GetString().Trim();
                if (string.IsNullOrEmpty(time))
                {
                    row++;
                    continue;
                }

                var processedColumns = new HashSet<int>();

                foreach (var g in groups)
                {
                    if (processedColumns.Contains(g.Index))
                        continue;

                    var cell = sheet.Cell(row, g.Index);
                    var mergedRange = sheet.MergedRanges.FirstOrDefault(r => r.Contains(cell));

                    if (mergedRange != null && IsMerge(mergedRange, g.Index, row))
                    {
                        var firstCol = mergedRange.FirstCell().Address.ColumnNumber;
                        var lastCol = mergedRange.LastCell().Address.ColumnNumber;
                        var lesson1 = ParseLesson(mergedRange.FirstCell().GetString());
                        var affectedGroups = groups.Where(gr => gr.Index >= firstCol && gr.Index <= lastCol).ToList();
                        foreach (var affectedGroup in affectedGroups)
                        {
                            if (lesson1 != null)
                                AddLesson(root, affectedGroup.Name, currentDay, "1", time, lesson1);

                            var cell2 = sheet.Cell(row + 1, affectedGroup.Index);
                            var mergedRange2 = sheet.MergedRanges.FirstOrDefault(r => r.Contains(cell2));

                            LessonInfo? lesson2 = null;
                            if (mergedRange2 != null && IsMerge(mergedRange2, affectedGroup.Index, row + 1))
                            {
                                lesson2 = ParseLesson(mergedRange2.FirstCell().GetString());
                            }
                            else
                            {
                                lesson2 = ParseLesson(row + 1 <= lastRow ? sheet.Cell(row + 1, affectedGroup.Index).GetString().Trim() : "");
                            }

                            if (lesson2 != null)
                                AddLesson(root, affectedGroup.Name, currentDay, "2", time, lesson2);

                            processedColumns.Add(affectedGroup.Index);
                        }
                    }
                    else
                    {
                        var lesson1 = ParseLesson(sheet.Cell(row, g.Index).GetString().Trim());
                        var lesson2 = ParseLesson(row + 1 <= lastRow ? sheet.Cell(row + 1, g.Index).GetString().Trim() : "");
                        if (lesson1 != null) AddLesson(root, g.Name, currentDay, "1", time, lesson1);
                        if (lesson2 != null) AddLesson(root, g.Name, currentDay, "2", time, lesson2);
                        processedColumns.Add(g.Index);
                    }
                }

                row += 2;
            }

            CleanEmpty(root);
            return root;
        }

        private void Preprocess(IXLWorksheet sheet)
        {
            int lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
            int lastCol = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;

            var colNames = Enumerable.Range(1, lastCol)
                .Select(c => new { Value = sheet.Cell(HeaderRow, c).GetString(), Index = c })
                .ToList();

            int colDay = colNames.FindIndex(x => x.Value == "Дни") + 1;
            int colTime = colNames.FindIndex(x => x.Value == "Группы Часы") + 1;

            int startCol = 3;
            int startRow = 4;

            for (int row = startRow; row + 1 <= lastRow; row += 2)
            {
                for (int col = startCol; col + 1 <= lastCol; col += 2)
                {
                    if (col == colDay || col == colTime || col + 1 == colDay || col + 1 == colTime)
                        continue;

                    var cell1 = sheet.Cell(row, col);
                    var cell2 = sheet.Cell(row, col + 1);
                    var cell3 = sheet.Cell(row + 1, col);
                    var cell4 = sheet.Cell(row + 1, col + 1);

                    bool hasLargeMerge = false;
                    foreach (var cell in new[] { cell1, cell2, cell3, cell4 })
                    {
                        var mergedRange = sheet.MergedRanges.FirstOrDefault(r => r.Contains(cell));
                        if (mergedRange != null)
                        {
                            int mergeWidth = mergedRange.LastCell().Address.ColumnNumber - mergedRange.FirstCell().Address.ColumnNumber + 1;
                            if (mergeWidth > 2)
                            {
                                hasLargeMerge = true;
                                break;
                            }
                        }
                    }

                    if (hasLargeMerge)
                        continue;

                    string text1 = GetCellText(sheet, cell1);
                    string text2 = GetCellText(sheet, cell2);
                    string text3 = GetCellText(sheet, cell3);
                    string text4 = GetCellText(sheet, cell4);

                    string normalized1 = Regex.Replace(text1, @"\s+", " ").Trim();
                    string normalized2 = Regex.Replace(text2, @"\s+", " ").Trim();
                    string normalized3 = Regex.Replace(text3, @"\s+", " ").Trim();
                    string normalized4 = Regex.Replace(text4, @"\s+", " ").Trim();

                    if (string.IsNullOrWhiteSpace(normalized1) && string.IsNullOrWhiteSpace(normalized2) &&
                        string.IsNullOrWhiteSpace(normalized3) && string.IsNullOrWhiteSpace(normalized4))
                    {
                        var range = sheet.Range(row, col, row + 1, col + 1);
                        range.Merge();
                        cell1.Value = normalized1;
                        continue;
                    }
                    if (!string.IsNullOrWhiteSpace(normalized1) &&
                        normalized1 == normalized2 && normalized1 == normalized3 && normalized1 == normalized4)
                    {
                        var range = sheet.Range(row, col, row + 1, col + 1);
                        range.Merge();
                        cell1.Value = normalized1;
                        continue;
                    }

                    if (normalized1 == normalized2 && !string.IsNullOrWhiteSpace(normalized1))
                    {
                        var range = sheet.Range(row, col, row, col + 1);
                        range.Merge();
                        cell1.Value = normalized1;
                    }

                    if (normalized3 == normalized4 && !string.IsNullOrWhiteSpace(normalized3))
                    {
                        var range = sheet.Range(row + 1, col, row + 1, col + 1);
                        range.Merge();
                        cell3.Value = normalized3;
                    }
                }
            }
        }

        private string GetCellText(IXLWorksheet sheet, IXLCell cell)
        {
            var mergedRange = sheet.MergedRanges.FirstOrDefault(r => r.Contains(cell));
            if (mergedRange != null)
                return mergedRange.FirstCell().GetString()?.Trim() ?? "";
            return cell.GetString()?.Trim() ?? "";
        }

        private bool IsMerge(IXLRange mergedRange, int colIndex, int row)
        {
            var first = mergedRange.FirstCell();
            var last = mergedRange.LastCell();
            return first.Address.RowNumber <= row && last.Address.RowNumber >= row &&
                   first.Address.ColumnNumber <= colIndex && last.Address.ColumnNumber >= colIndex &&
                   first.Address.ColumnNumber < last.Address.ColumnNumber;
        }

        private void AddLesson(Root root, string group, string day, string week, string time, LessonInfo lesson) =>
            root.Groups[group][day].First(w => w.NumberWeek == week).Schedule[time] = lesson;

        private LessonInfo? ParseLesson(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            raw = raw.Replace('\r', ' ').Replace('\u00A0', ' ');
            var lines = raw.Split('\n');
            int fioIndex = lines.Select((line, i) => new { line, i })
                .FirstOrDefault(x => FioRegex.IsMatch(x.line) || Ranks.Any(r => x.line.IndexOf(r, StringComparison.OrdinalIgnoreCase) >= 0))?.i ?? -1;

            var li = ParseFioLine(lines[fioIndex].Trim());
            string namePart = string.Join(" ", lines.Take(fioIndex)).Trim();

            if (!string.IsNullOrWhiteSpace(namePart))
            {
                namePart = RemoveRanksFromText(namePart);
            }

            if (string.IsNullOrWhiteSpace(li.Cabinet))
            {
                var cabMatch = lines.Skip(fioIndex + 1).Select(l => CabRegex.Match(l.Trim())).FirstOrDefault(m => m.Success);
                if (cabMatch != null) li.Cabinet = cabMatch.Value.Trim();
            }

            if (!string.IsNullOrWhiteSpace(namePart))
                li.Title = string.IsNullOrWhiteSpace(li.Title) ? namePart : namePart + " " + li.Title;

            if (!string.IsNullOrWhiteSpace(li.Title))
                li.Title = RemoveRanksFromText(li.Title);

            return li;
        }

        private LessonInfo ParseFioLine(string text)
        {
            text = Regex.Replace(text, @"\s+", " ").Trim();
            string rank = Ranks.FirstOrDefault(r => text.StartsWith(r, StringComparison.OrdinalIgnoreCase)) ?? "";
            var m = FioRegex.Match(text);

            if (!m.Success) return new LessonInfo { FIO = "", Cabinet = "", Title = "" };

            string fio = m.Value.Trim();
            string before = m.Index > 0 ? text.Substring(0, m.Index).Trim() : "";
            string after = m.Index + m.Length < text.Length ? text.Substring(m.Index + m.Length).Trim() : "";

            if (!string.IsNullOrWhiteSpace(before))
                before = RemoveRanksFromText(before);

            before = before?.Replace('\r', ' ').Replace('\n', ' ').Trim() ?? "";
            after = after?.Replace('\r', ' ').Replace('\n', ' ').Trim() ?? "";
            fio = fio?.Replace('\r', ' ').Replace('\n', ' ').Trim() ?? "";

            return new LessonInfo
            {
                FIO = string.IsNullOrEmpty(rank) ? fio : rank + " " + fio,
                Title = before,
                Cabinet = after
            };
        }

        private static void CleanEmpty(Root root)
        {
            foreach (var g in root.Groups.Keys.ToList())
            {
                foreach (var d in root.Groups[g].Keys.ToList())
                {
                    root.Groups[g][d].RemoveAll(wk => wk.Schedule.Count == 0);
                    if (root.Groups[g][d].Count == 0)
                        root.Groups[g].Remove(d);
                }
            }
        }

        private static string RemoveRanksFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            string result = text;

            foreach (var rank in Ranks)
            {
                int index;
                while ((index = result.IndexOf(rank, StringComparison.OrdinalIgnoreCase)) >= 0)
                {
                    int start = index;
                    int length = rank.Length;

                    if (start > 0 && char.IsWhiteSpace(result[start - 1]))
                    {
                        start--;
                        length++;
                    }

                    if (start + length < result.Length && char.IsWhiteSpace(result[start + length]))
                    {
                        length++;
                    }

                    result = result.Remove(start, length).Trim();
                }
            }

            var rankParts = new[] { "тренер-", "ст.", "ст ", "доц.", "доц ", "асс.", "асс ", "проф.", "проф ", "преподаватель", "ассистент" };
            foreach (var part in rankParts)
            {
                int index;
                while ((index = result.IndexOf(part, StringComparison.OrdinalIgnoreCase)) >= 0)
                {
                    int start = index;
                    int length = part.Length;

                    if (start > 0 && char.IsWhiteSpace(result[start - 1]))
                    {
                        start--;
                        length++;
                    }

                    if (start + length < result.Length && (char.IsWhiteSpace(result[start + length]) || result[start + length] == '-'))
                    {
                        length++;
                    }

                    result = result.Remove(start, length).Trim();
                }
            }
            result = Regex.Replace(result, @"\s+", " ").Trim();
            return result;
        }

        private static string NormalizeDay(string raw)
        {
            string normalized = Regex.Replace(raw.ToLower(), @"\s+", "");
            var dayTranslations = new Dictionary<string, string>
            {
                { "понедельник", "Monday" },
                { "вторник", "Tuesday" },
                { "среда", "Wednesday" },
                { "четверг", "Thursday" },
                { "пятница", "Friday" },
                { "суббота", "Saturday" },
                { "воскресенье", "Sunday" }
            };

            return dayTranslations.TryGetValue(normalized, out string? englishDay) ? englishDay : normalized;
        }
    }
}

