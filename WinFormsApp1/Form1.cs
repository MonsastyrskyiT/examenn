using System.Text;
using System.Text.RegularExpressions;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly List<string> BadWords = new List<string>();
        private readonly string[] AllowedExtensions = [".txt", ".log", ".csv", ".json", ".xml", ".cs"];

        private enum SearchStage
        {
            CollectingFiles,
            SearchingFiles
        }

        private sealed class SearchProgressInfo
        {
            public SearchStage Stage { get; init; }

            public int ProcessedFiles { get; init; }

            public int TotalFiles { get; init; }

            public int DiscoveredFiles { get; init; }

            public string CurrentFile { get; init; } = string.Empty;
        }

        private sealed class SearchSummary
        {
            public List<string> FoundResults { get; } = new List<string>();

            public List<string> FailedFiles { get; } = new List<string>();
        }

        public Form1()
        {
            InitializeComponent();
            ResetProgressIndicators();
        }

        private void AddBadWord()
        {
            string inputText = textBoxInput.Text.Trim();

            if (!string.IsNullOrEmpty(inputText))
            {
                BadWords.Add(inputText);
                textBoxInput.Clear();
                textBoxInput.Focus();
            }
        }

        private void SearchInFile(string filePath, SearchSummary summary)
        {
            try
            {
                string content = File.ReadAllText(filePath);

                foreach (string badWord in BadWords)
                {
                    if (content.IndexOf(badWord, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        summary.FoundResults.Add($"Found word '{badWord}' in file: {filePath}");
                    }
                }
            }
            catch (Exception ex)
            {
                summary.FailedFiles.Add($"{filePath} ({ex.Message})");
            }
        }

        private string ReplaceBadWords(string text)
        {
            string result = text;

            foreach (string badWord in BadWords)
            {
                result = Regex.Replace(
                    result,
                    Regex.Escape(badWord),
                    "*******",
                    RegexOptions.IgnoreCase);
            }

            return result;
        }

        private string GetUniqueFilePath(string folder, string fileName)
        {
            string path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
                return path;

            string nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            int counter = 1;

            while (File.Exists(path))
            {
                path = Path.Combine(folder, $"{nameWithoutExtension}_{counter}{extension}");
                counter++;
            }

            return path;
        }

        private bool IsAllowedExtension(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            return AllowedExtensions.Contains(extension);
        }

        private List<string> GetFilesToSearch(string path, IProgress<SearchProgressInfo> progress)
        {
            List<string> filesToSearch = new List<string>();

            if (File.Exists(path))
            {
                if (IsAllowedExtension(path))
                {
                    filesToSearch.Add(path);
                }

                progress.Report(new SearchProgressInfo
                {
                    Stage = SearchStage.CollectingFiles,
                    DiscoveredFiles = filesToSearch.Count,
                    CurrentFile = path
                });

                return filesToSearch;
            }

            int discoveredFiles = 0;

            foreach (string filePath in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
            {
                if (!IsAllowedExtension(filePath))
                {
                    continue;
                }

                filesToSearch.Add(filePath);
                discoveredFiles++;

            }

            progress.Report(new SearchProgressInfo
            {
                Stage = SearchStage.CollectingFiles,
                DiscoveredFiles = discoveredFiles,
                CurrentFile = string.Empty
            });

            return filesToSearch;
        }

        private SearchSummary SearchFiles(List<string> filesToSearch, IProgress<SearchProgressInfo> progress)
        {
            SearchSummary summary = new SearchSummary();

            for (int index = 0; index < filesToSearch.Count; index++)
            {
                string filePath = filesToSearch[index];
                SearchInFile(filePath, summary);

                progress.Report(new SearchProgressInfo
                {
                    Stage = SearchStage.SearchingFiles,
                    ProcessedFiles = index + 1,
                    TotalFiles = filesToSearch.Count,
                    CurrentFile = filePath
                });
            }

            return summary;
        }

        private void SetSearchState(bool isSearching)
        {
            bttStart.Enabled = !isSearching;
            ButtnAdBadworlds.Enabled = !isSearching;
            textBoxInput.Enabled = !isSearching;
            path2.Enabled = !isSearching;
            UseWaitCursor = isSearching;

            progressBarCurrent.Style = isSearching ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            progressBarCurrent.MarqueeAnimationSpeed = isSearching ? 30 : 0;
            progressBarCurrent.Value = 0;

            progressBarOverall.Minimum = 0;
            progressBarOverall.Maximum = 1;
            progressBarOverall.Value = 0;

            labelStatus.Text = isSearching ? "Preparing search..." : string.Empty;
            labelProgress.Text = string.Empty;
        }

        private void UpdateProgressIndicators(SearchProgressInfo info)
        {
            if (info.Stage == SearchStage.CollectingFiles)
            {
                labelStatus.Text = string.IsNullOrEmpty(info.CurrentFile)
                    ? "Scanning folders..."
                    : $"Scanning: {Path.GetFileName(info.CurrentFile)}";

                labelProgress.Text = $"Files found: {info.DiscoveredFiles}";
                return;
            }
        }

        private void ResetProgressIndicators()
        {
            progressBarCurrent.Style = ProgressBarStyle.Blocks;
            progressBarCurrent.MarqueeAnimationSpeed = 0;
            progressBarCurrent.Value = 0;
            progressBarOverall.Minimum = 0;
            progressBarOverall.Maximum = 1;
            progressBarOverall.Value = 0;
            labelStatus.Text = string.Empty;
            labelProgress.Text = string.Empty;
        }

        private string BuildResultsMessage(SearchSummary summary)
        {
            StringBuilder messageBuilder = new StringBuilder();

            if (summary.FoundResults.Count == 0)
            {
                messageBuilder.Append("No matches found.");
            }
            else
            {
                messageBuilder.Append(string.Join(Environment.NewLine, summary.FoundResults));
            }

            if (summary.FailedFiles.Count > 0)
            {
                messageBuilder.Append(Environment.NewLine);
                messageBuilder.Append(Environment.NewLine);
                messageBuilder.Append($"Could not read {summary.FailedFiles.Count} file(s):");
                messageBuilder.Append(Environment.NewLine);

                IEnumerable<string> preview = summary.FailedFiles.Take(5);
                messageBuilder.Append(string.Join(Environment.NewLine, preview));

                if (summary.FailedFiles.Count > 5)
                {
                    messageBuilder.Append(Environment.NewLine);
                    messageBuilder.Append("...");
                }
            }

            return messageBuilder.ToString();
        }

        private async Task StartSearchAsync()
        {
            string path = path2.Text.Trim();

            if (BadWords.Count == 0)
            {
                MessageBox.Show("Add at least one word to search for.");
                return;
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show("Enter a file or folder path.");
                return;
            }

            if (!File.Exists(path) && !Directory.Exists(path))
            {
                MessageBox.Show("The specified path was not found.");
                return;
            }

            SetSearchState(true);

            IProgress<SearchProgressInfo> progress = new Progress<SearchProgressInfo>(UpdateProgressIndicators);
            List<string> filesToSearch;

            try
            {
                filesToSearch = await Task.Run(() => GetFilesToSearch(path, progress));
            }
            catch (Exception ex)
            {
                SetSearchState(false);
                MessageBox.Show($"Failed to read the specified path.{Environment.NewLine}{ex.Message}");
                return;
            }

            if (filesToSearch.Count == 0)
            {
                SetSearchState(false);
                MessageBox.Show("No supported files were found at the specified path.");
                return;
            }

            SearchSummary summary;

            try
            {
                summary = await Task.Run(() => SearchFiles(filesToSearch, progress));
            }
            finally
            {
                UseWaitCursor = false;
            }

            progressBarCurrent.Style = ProgressBarStyle.Blocks;// не смог реализовать взал с интернета
            progressBarCurrent.MarqueeAnimationSpeed = 0;
            progressBarCurrent.Value = progressBarCurrent.Maximum;
            progressBarOverall.Value = progressBarOverall.Maximum;
            labelStatus.Text = "Search completed.";
            labelProgress.Text = $"{filesToSearch.Count} / {filesToSearch.Count} files";

            bttStart.Enabled = true;
            ButtnAdBadworlds.Enabled = true;
            textBoxInput.Enabled = true;
            path2.Enabled = true;

            MessageBox.Show(BuildResultsMessage(summary), "Search results");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void PrintWorlds_TextChanged(object sender, EventArgs e)
        {
        }

        private async void bttStart_Click(object sender, EventArgs e)
        {
            await StartSearchAsync();
        }

        private void ButtnAdBadworlds_Click(object sender, EventArgs e)
        {
            AddBadWord();
        }
    }
}
