using System.Collections.Generic;
using Nop.Web.Framework.Mvc;
using Nop.Web.Models.Media;

namespace Nop.Web.Models.Catalog
{
    public partial class ManufacturerNavigationModel : BaseNopModel
    {
        public ManufacturerNavigationModel()
        {
            this.Manufacturers = new List<ManufacturerBriefInfoModel>();
        }

        public IList<ManufacturerBriefInfoModel> Manufacturers { get; set; }

        public int TotalManufacturers { get; set; }
    }

    public partial class ManufacturerBriefInfoModel : BaseNopEntityModel
    {
        public ManufacturerBriefInfoModel()
        {
            PictureModel = new PictureModel();
        }
        public string Name { get; set; }
        public PictureModel PictureModel { get; set; }

        public string SeName { get; set; }
        
        public bool IsActive { get; set; }
    }
}