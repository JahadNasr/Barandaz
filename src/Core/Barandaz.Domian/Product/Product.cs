using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Product
{
    public class Product
    {
        /// <summary>
        /// شناسه یکتای محصول (تولید شده توسط Snowflake)
        /// </summary>
        public long Id { get; private set; }
       public string Name { get; private set; }
        public string Category { get; private set; }
        public string Description { get; private set; }

        /// <summary>
        /// آدرس تصویر اصلی محصول
        /// </summary>
        public string ImageUrl { get; private set; }

        public ProductUnitOfMeasure UnitOfMeasure { get; private set; }

        /// <summary>
        /// درصد کارمزد پایه سامانه برای معامله این کالا (مثلا 0.015 برای 1.5 درصد)
        /// </summary>
        public decimal FeePercentage { get; private set; }

        /// <summary>
        /// درصد جریمه انصراف خریدار برای این کالا (کسر از وجه التزام)
        /// </summary>
        public decimal PenaltyPercentage { get; private set; }

        /// <summary>
        /// آیا این کالا برای عرضه در تالار فعال/مجاز است؟ (توسط ادمین کنترل می‌شود)
        /// </summary>
        public bool IsActive { get; private set; }


        private Product() { }

        public Product(long id, string name, string category,  string description,
                       string imageUrl, ProductUnitOfMeasure unitOfMeasure,
                       decimal feePercentage, decimal penaltyPercentage)
        {
            Id = id;
            Name = name;
            Category = category;
           Description = description;
            ImageUrl = imageUrl;
            UnitOfMeasure = unitOfMeasure;
            FeePercentage = feePercentage;
            PenaltyPercentage = penaltyPercentage;

           IsActive = true;
        }

        public void UpdateFinancialSettings(decimal newFeePercentage, decimal newPenaltyPercentage)
        {
            FeePercentage = newFeePercentage;
            PenaltyPercentage = newPenaltyPercentage;
        }

        public void ToggleActiveStatus(bool status)
        {
            IsActive = status;
        }
    }

  
}
