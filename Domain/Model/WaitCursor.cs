using System;

namespace Globus.Docs.UniversalReports.Domain
{
    public class WaitCursorHelper : IDisposable
    {
        private bool waitCursor;

        public WaitCursorHelper(bool useWaitCursor)
        {
            waitCursor = System.Windows.Forms.Application.UseWaitCursor;
            System.Windows.Forms.Application.UseWaitCursor = useWaitCursor;
        }

        public void Dispose()
        {
            System.Windows.Forms.Application.UseWaitCursor = waitCursor;
        }
    }
}
