using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

namespace ProjectWindowHistory
{
    public class ProjectBrowserShortcutContext : IShortcutContext
    {
        private readonly System.Type _projectBrowserType;

        public ProjectBrowserShortcutContext()
        {
            _projectBrowserType = System.Type.GetType("UnityEditor.ProjectBrowser,UnityEditor");
        }

        public bool active => EditorWindow.focusedWindow != null && EditorWindow.focusedWindow.GetType() == _projectBrowserType;
    }

    [InitializeOnLoad]
    public static class ProjectWindowHistoryShortcut
    {
        private static readonly ProjectBrowserShortcutContext _context = new();
        
        static ProjectWindowHistoryShortcut()
        {
            ShortcutManager.RegisterContext(_context);
            AssemblyReloadEvents.beforeAssemblyReload += UnregisterContext;
        }

        private static void UnregisterContext()
        {
            ShortcutManager.UnregisterContext(_context);
        }

        [Shortcut("Project Browser/Go back one folder", typeof(ProjectBrowserShortcutContext), KeyCode.Mouse3)]
        public static void UndoShortcut()
        {
            ProjectWindowHistoryManager.UndoLastProjectWindow();
        }

        [Shortcut("Project Browser/Go forward one folder", typeof(ProjectBrowserShortcutContext), KeyCode.Mouse4)]
        public static void RedoShortcut()
        {
            ProjectWindowHistoryManager.RedoLastProjectWindow();
        }
    }
}