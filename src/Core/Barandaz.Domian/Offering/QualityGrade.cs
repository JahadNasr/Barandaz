using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{

    public sealed class QualityGrade : ValueObject
    {
        public int StandardId { get; private set; }
        public string GradeName { get; private set; }

        private QualityGrade(int standardId, string gradeName)
        {
            if (standardId <= 0)
                throw new ArgumentException("شناسه استاندارد نامعتبر است", nameof(standardId));

            if (string.IsNullOrWhiteSpace(gradeName))
                throw new ArgumentException("نام درجه کیفی نمی‌تواند خالی باشد", nameof(gradeName));

            StandardId = standardId;
            GradeName = gradeName;
        }

        public static QualityGrade Create(int standardId, string gradeName)
        {
            return new QualityGrade(standardId, gradeName);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return StandardId;
            yield return GradeName;
        }

        public override string ToString() => GradeName;
    }
}
