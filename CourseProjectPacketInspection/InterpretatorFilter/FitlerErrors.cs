using NetworkInspector.Filter.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterpretatorFilter
{
    public class FitlerErrors(FilterErrorKind type, string text) : Exception(text) {
        public FilterErrorKind KindError { get; set; } = type;
    }
}
