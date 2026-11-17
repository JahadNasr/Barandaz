using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{
    public class OfferingAttachment : Entity<long>
    {
        public OfferingId OfferingId { get; set; }

        // نام اصلی فایل
        public string FileName { get; set; }

        // نام تصادفی فایل در سرور
        public string StoredFileName { get; set; }

        // مسیر ذخیره فایل
        public string FilePath { get; set; }

        // نوع فایل
        public string ContentType { get; set; }

        // حجم فایل برحسب بایت
        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}
