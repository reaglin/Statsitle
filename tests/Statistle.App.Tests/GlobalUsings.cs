global using MarkdownView = Learning.Wpf.Controls.MarkdownView;
global using QuizView = Learning.Wpf.Controls.QuizView;

namespace Statistle.App.Tests
{
    /// <summary>What a lesson's page has on it.</summary>
    internal static class PageMarks
    {
        private static IEnumerable<string> Links(System.Windows.DependencyObject root) =>
            System.Windows.LogicalTreeHelper.GetChildren(root).OfType<System.Windows.DependencyObject>()
                .SelectMany(c => c is System.Windows.Documents.Hyperlink h ? [new System.Windows.Documents.TextRange(h.ContentStart, h.ContentEnd).Text] : Links(c));

        /// <summary>The ✎ marks after paragraphs with a note.</summary>
        public static int Notes(this MarkdownView view) => Links(view.Document).Count(t => t.Contains('✎'));

        /// <summary>The key terms marked (a dotted underline).</summary>
        public static int Terms(this MarkdownView view, global::Learning.Core.Content.Glossary glossary) => Links(view.Document).Count(t => glossary.Find(t) is not null);
    }
}
