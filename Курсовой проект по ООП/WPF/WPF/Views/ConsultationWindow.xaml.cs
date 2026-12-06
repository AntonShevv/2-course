using System;
using System.Windows;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.Validation;
using WPF.ViewModels;

namespace WPF
{
    public partial class ConsultationWindow : Window
    {
        public ConsultationWindow()
        {
            InitializeComponent();
            this.Cursor = CursorSet.SetCursor();
            DataContext = new ConsultationViewModel(Session.CurrentUser);
        }
    }
}