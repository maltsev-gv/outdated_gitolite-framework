﻿namespace Resto.Framework.Common.Print.VirtualTape.Fonts
 {
     public sealed class BellFont : Font
     {
         public delegate string ConvertToBellDelegate(int pin);
         public ConvertToBellDelegate ConvertToBell { get; set; }
     }
 }