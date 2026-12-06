using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Resources;

namespace WPF.Resources.Cursors
{
    public static class CursorSet
    {
        public static Cursor SetCursor()
        {

            StreamResourceInfo sri = Application.GetResourceStream(new Uri("Resources/Cursors/pointer.cur", UriKind.Relative));
            Cursor customCursor = new Cursor(sri.Stream);
            return customCursor;

        }

    }
}
