using System;
using System.Runtime.InteropServices;

namespace SHARP
{
    internal class OMethod
    {
        [Serializable]
        [ComVisible(true)]
        public enum OMethods
        {
            TelegramBot,
            MyPrivateServer,
            myPanel
        }
    }
}
