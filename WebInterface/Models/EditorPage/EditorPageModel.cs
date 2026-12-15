using FileTypeChecker.Types;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.DirectoryServices.ActiveDirectory;
using System.Text;
using WebInterface.Views.Editor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebInterface.Models.Editor
{
    public class EditorPageModel
    {
        private EditorPage _view { get; init; }
        public EditorPageModel(ref EditorPage page) {
            _view = page;
        }


    }
}
