using System;
using System.Collections.Generic;
using System.Text;

namespace App.utils
{
    public interface IMauiDispatcher
    {
        public void Invoke(Action func);
    }
}
