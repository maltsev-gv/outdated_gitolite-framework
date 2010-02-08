using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Common.Log
{
    public class ActionLog
    {
        private const int EntriesMaxCount = 100;
        public static readonly ActionLog Instance = new ActionLog();
        private readonly Queue Entries = new Queue(EntriesMaxCount);
        private object LastEntry { get; set; }

        private ActionLog() { }

        public void LogAction(string actionName)
        {
            Enqueue(new ActionLogEntry(actionName));
        }
        
        public void LogAction(string actionName, object param)
        {
            Enqueue(new ActionLogEntry(actionName, param));
        }

        public void LogMessageBox(string text, string caption, string result)
        {
            Enqueue(new MessageBoxLogEntry(text, caption, result));
        }

        public void LogNavigationFrom(Type oldState)
        {
            if (LastEntry is NavigationLogEntry)
                ((NavigationLogEntry)LastEntry).AddNavigationFrom(oldState);
            else
                Enqueue(new NavigationLogEntry(false, false, oldState));
        }


        public void LogNavigationBackFrom(Type oldState)
        {
            if (LastEntry is NavigationLogEntry)
                ((NavigationLogEntry)LastEntry).AddNavigationBackFrom(oldState);
            else
                Enqueue(new NavigationLogEntry(true, false, oldState));
        }

        public void LogNavigationTo(Type newState)
        {
            if (LastEntry is NavigationLogEntry)
                ((NavigationLogEntry)LastEntry).AddNavigationTo(newState);
            else
                Enqueue(new NavigationLogEntry(false, true, newState));
        }

        public void LogNavigationBackTo(Type newState)
        {
            if (LastEntry is NavigationLogEntry)
                ((NavigationLogEntry)LastEntry).AddNavigationTo(newState);
            else
                Enqueue(new NavigationLogEntry(true, true, newState));
        }

        public string[] GetLogStrings()
        {
            return GetLogStrings(false);
        }

        public string[] GetLogStrings(bool clearLog)
        {
            object[] entries;
            lock (Entries.SyncRoot)
            {
                entries = Entries.ToArray();
                if (clearLog)
                    Entries.Clear();
            }
            return Array.ConvertAll(entries, e => e.ToString());
        }

        private void Enqueue(object entry)
        {
            lock (Entries.SyncRoot)
            {
                if (Entries.Count == EntriesMaxCount)
                    Entries.Dequeue();
                Entries.Enqueue(entry);
                LastEntry = entry;
            }
        }

        private struct ActionLogEntry
        {
            private readonly string ActionName;
            private readonly string Param;
            private readonly DateTime Dt;

            public ActionLogEntry(string actionName)
            {
                ActionName = actionName;
                Param = null;
                Dt = DateTime.Now;
            }

            public ActionLogEntry(string actionName, object param)
            {
                ActionName = actionName;
                Param = param == null ? null : param.ToString();
                Dt = DateTime.Now;
            }

            public override string ToString()
            {
                return Param == null
                    ? string.Format("{0:dd.MM.yy hh:mm:ss.fff}, {1}", Dt, ActionName)
                    : string.Format("{0:dd.MM.yy hh:mm:ss.fff}, {1}, {2}", Dt, ActionName, Param);
            }

            public override bool Equals(object obj)
            {
                return obj is ActionLogEntry && Equals((ActionLogEntry)obj);
            }

            private bool Equals(ActionLogEntry other)
            {
                return Equals(other.ActionName, ActionName);
            }

            public override int GetHashCode()
            {
                return (ActionName != null ? ActionName.GetHashCode() : 0);
            }
        }

        private struct MessageBoxLogEntry
        {
            private readonly string Text;
            private readonly string Caption;
            private readonly string Result;
            private readonly DateTime Dt;

            public MessageBoxLogEntry(string text, string caption, string result)
            {
                Text = text;
                Caption = caption;
                Result = result;
                Dt = DateTime.Now;
            }

            public override string ToString()
            {
                return string.Format("{0:dd.MM.yy hh:mm:ss.fff}, MessageBox \"{1}:{2}\" -> {3} ", Dt, Text, Caption, Result);
            }
        }

        private struct ChooserLogEntry
        {
            
        }

        private struct NavigationLogEntry
        {
            private readonly Stack<Navigation> Navigations;
            private readonly DateTime Dt;

            public NavigationLogEntry(bool isBack, bool isTo, Type stateType)
            {
                Navigations = new Stack<Navigation>();
                Dt = DateTime.Now;
                var nav = new Navigation { IsBack = isBack };
                if (isTo)
                    nav.StateTo = stateType;
                else
                    nav.StateFrom = stateType;
                Navigations.Push(nav);
            }

            public void AddNavigationFrom(Type stateType)
            {
                Navigations.Push(new Navigation { IsBack = false, StateFrom = stateType });
            }

            public void AddNavigationBackFrom(Type stateType)
            {
                Navigations.Push(new Navigation { IsBack = true, StateFrom = stateType });
            }

            public void AddNavigationTo(Type stateType)
            {
                var last = Navigations.Pop();
                last.StateTo = stateType;
                Navigations.Push(last);
            }

            public override string ToString()
            {
                var navs = Navigations.ToArray();
                var navsStr = new string[Navigations.Count];

                for (var i = 0; i < navs.Length; i++)
                    navsStr[i] = navs[navs.Length - i - 1].ToString();

                return string.Format("{0:dd.MM.yy hh:mm:ss.fff}, {1}", Dt, string.Join(", ", navsStr));
            }

            public override bool Equals(object obj)
            {
                return obj is NavigationLogEntry && Equals((NavigationLogEntry)obj);
            }

            private bool Equals(NavigationLogEntry other)
            {
                return ReferenceEquals(other.Navigations, Navigations);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    var result = (Navigations != null ? Navigations.GetHashCode() : 0);
                    return result;
                }
            }

            private struct Navigation
            {
                public Type StateFrom;
                public Type StateTo; 
                public bool IsBack;

                public override string ToString()
                {
                    return IsBack
                        ? string.Format("{0} <-> {1}", StateFrom == null ? "" : StateFrom.Name, StateTo == null ? "" : StateTo.Name)
                        : string.Format("{0} >-> {1}", StateFrom == null ? "" : StateFrom.Name, StateTo == null ? "" : StateTo.Name);
                }
            }
        }
    }
}