using Barandaz.Domian.Framework;


namespace Barandaz.Domian.Offering
{
    public static class OfferingErrors
    {
        public static Error NotFound(long offeringId)
          => Error.Create(
              code: "Offering.NotFound",
              message: "این عرضه پیدا نشد",
              details: new Dictionary<string, object>
              {
                  ["OfferingId"] = offeringId
              });
        public static Error MinimumOrder(decimal minimumAmount)
         => Error.Validation(
             code: "Offering.MinimumOrder",
             message: $"حداقل مبلغ سفارش باید {minimumAmount} باشد",
             ("MinimumAmount", minimumAmount)
         );

        public static Error OfferingIsInactive(long offeringId)
            => Error.Create(
                code: "Offering.Inactive",
                message: "این عرضه در حال حاضر غیرفعال است",
                details: new Dictionary<string, object>
                {
                    ["OfferingId"] = offeringId
                });
        public static Error OfferingNotReservable(string status)
           => Error.Create(
               code: "Offering.NotReservable",
               message: "این عرضه در حال حاضر غیر قابل رزرو است",
               details: new Dictionary<string, object>
               {
                   ["Status"] = status
               });

        public static Error ModificationMessageEmpty(string status)
           => Error.Create(
               code: "Offering.ModificationMessageEmpty",
               message: "متن اصلاح نمیتواند خالی باشد",
               details: new Dictionary<string, object>
               {
                   ["Status"] = status
               });
        public static Error NotDraft(string status)
         => Error.Create(
             code: "Offering.NotDraft",
             message: "این عرضه در وضعیت پیش نویس نیست و حال حاضر غیر قابل رزرو است",
             details: new Dictionary<string, object>
             {
                 ["Status"] = status
             });
        public static Error NotAggregatable(string status)
       => Error.Create(
           code: "Offering.NotDraft",
           message: "این عرضه در وضعیت تایید نیست و حال حاضر غیر قابل رزرو است",
           details: new Dictionary<string, object>
           {
               ["Status"] = status
           });
        public static Error AggregatedCannotMoveToBoard()
     => Error.Create(
         code: "Offering.NotDraft",
         message: "این عرضه امکان انتقال به تابلو را ندارد ");
       
        
        public static Error InsufficientWeight(decimal availableWeight)
          => Error.Create(
              code: "Offering.InsufficientWeight",
              message: "وزن درخواستی بیش از موجودی است",
              details: new Dictionary<string, object>
              {
                  ["AvailableWeight"] = availableWeight
              });
        public static Error MoreConfrimWeight(decimal weight)
         => Error.Create(
         code: "Offering.MoreConfrimWeight",
         message: "وزن تایید شده بیش از وزن رزرو شده است",
         details: new Dictionary<string, object>
         {
             ["Weight"] = weight
         });
        public static Error CancelReservation(decimal weight)
          => Error.Create(
        code: "Offering.CancelReservation",
        message: "وزن لغو شده بیش از وزن رزرو شده است",
        details: new Dictionary<string, object>
        {
            ["Weight"] = weight
        });

        public static Error NotExpired(string status)
          => Error.Create(
              code: "Offering.NotExpired",
              message: "این عرضه قابل منقضی شدن نیست",
              details: new Dictionary<string, object>
              {
                  ["Status"] = status
              });
        public static Error NotAllowSealdOfferSaled(string status)
        => Error.Create(
            code: "Offering.NotAllowSealdOfferSaled",
            message: "عرضه فروخته شده قابل لغو نیست",
            details: new Dictionary<string, object>
            {
                ["Status"] = status
            });

        public static Error NotAllowSealdReservedOffer(string status)
     => Error.Create(
         code: "Offering.NotAllowSealdOfferSaled",
         message: "عرضه با رزرو فعال قابل لغو نیست",
         details: new Dictionary<string, object>
         {
             ["Status"] = status
         });
        public static Error OfferingAlreadyHasBroker(string status)
     => Error.Create(
         code: "Offering.OfferingAlreadyHasBroker",
         message: "عرضه در حال حاضر یک کارگزار دارد و نمیتوان کارگزار دیگری برای ان انتخاب کرد",
         details: new Dictionary<string, object>
         {
             ["Status"] = status
         });
    }


}
