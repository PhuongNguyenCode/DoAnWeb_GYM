using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_GYM_CHINH.Models
{
    public class LienHeModel
    {
        public int MaDanhGia { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public Nullable<int> SDT { get; set; }
        public string PhanHoi { get; set; }
    }
}