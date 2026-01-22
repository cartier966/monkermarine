using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Globalization;
using System.Web.UI.WebControls;
using HtmlAgilityPack;
using HapCss;

using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Tax;
using Nop.Core.Domain.Vendors;
using Nop.Core.Infrastructure;
using Nop.Services;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Discounts;
using Nop.Services.ExportImport;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Date;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Services.Vendors;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Kendoui;
using Nop.Web.Framework.Mvc;


namespace Nop.Web
{
    public class TempProdHolder
    {
        public Product prod { get; set; }
        public Dictionary<string, TempChildProdHolder> nodeDic { get; set; }
        public HtmlNode node { get; set; }
        public int count
        {
            get
            {
                return nodeDic.Count;
            }
        }
        public TempProdHolder()
        {
            nodeDic = new Dictionary<string, TempChildProdHolder>();
        }
    }
    public class TempChildProdHolder
    {
         public HtmlNode node { get; set; }
        public string url { get; set; }

    }
    public class ProductScrapeHelper
    {
        private readonly IProductService _productService;
        private readonly IProductTemplateService _productTemplateService;
        private readonly ICategoryService _categoryService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ICustomerService _customerService;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IWorkContext _workContext;
        private readonly ILanguageService _languageService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly ISpecificationAttributeService _specificationAttributeService;
        private readonly IPictureService _pictureService;
        private readonly ITaxCategoryService _taxCategoryService;
        private readonly IProductTagService _productTagService;
        private readonly ICopyProductService _copyProductService;
        private readonly IPdfService _pdfService;
        private readonly IExportManager _exportManager;
        private readonly IImportManager _importManager;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly IPermissionService _permissionService;
        private readonly IAclService _aclService;
        private readonly IStoreService _storeService;
        private readonly IOrderService _orderService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IVendorService _vendorService;
        private readonly IDateRangeService _dateRangeService;
        private readonly IShippingService _shippingService;
        private readonly IShipmentService _shipmentService;
        private readonly ICurrencyService _currencyService;
        private readonly CurrencySettings _currencySettings;
        private readonly IMeasureService _measureService;
        private readonly MeasureSettings _measureSettings;
        private readonly ICacheManager _cacheManager;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IDiscountService _discountService;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IBackInStockSubscriptionService _backInStockSubscriptionService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IDownloadService _downloadService;
        private readonly ISettingService _settingService;
        private readonly TaxSettings _taxSettings;
        private readonly VendorSettings _vendorSettings;
        public ProductScrapeHelper()
        {
            _productService = EngineContext.Current.Resolve<IProductService>();
            _productService = EngineContext.Current.Resolve<IProductService>();
            _productTemplateService = EngineContext.Current.Resolve<IProductTemplateService>();
            _categoryService = EngineContext.Current.Resolve<ICategoryService>();
            _manufacturerService = EngineContext.Current.Resolve<IManufacturerService>();
            _customerService = EngineContext.Current.Resolve<ICustomerService>();
            _urlRecordService = EngineContext.Current.Resolve<IUrlRecordService>();
            _workContext = EngineContext.Current.Resolve<IWorkContext>();
            _languageService = EngineContext.Current.Resolve<ILanguageService>();
            _localizationService = EngineContext.Current.Resolve<ILocalizationService>();
            _localizedEntityService = EngineContext.Current.Resolve<ILocalizedEntityService>();
            _specificationAttributeService = EngineContext.Current.Resolve<ISpecificationAttributeService>();
            _pictureService = EngineContext.Current.Resolve<IPictureService>();
            _taxCategoryService = EngineContext.Current.Resolve<ITaxCategoryService>();
            _productTagService = EngineContext.Current.Resolve<IProductTagService>();
            _copyProductService = EngineContext.Current.Resolve<ICopyProductService>();
            _pdfService = EngineContext.Current.Resolve<IPdfService>();
            _exportManager = EngineContext.Current.Resolve<IExportManager>();
            _importManager = EngineContext.Current.Resolve<IImportManager>();
            _customerActivityService = EngineContext.Current.Resolve<ICustomerActivityService>();
            _permissionService = EngineContext.Current.Resolve<IPermissionService>();
            _aclService = EngineContext.Current.Resolve<IAclService>();
            _storeService = EngineContext.Current.Resolve<IStoreService>();
            _orderService = EngineContext.Current.Resolve<IOrderService>();
            _storeMappingService = EngineContext.Current.Resolve<IStoreMappingService>();
            _vendorService = EngineContext.Current.Resolve<IVendorService>();
            _dateRangeService = EngineContext.Current.Resolve<IDateRangeService>();
            _shippingService = EngineContext.Current.Resolve<IShippingService>();
            _shipmentService = EngineContext.Current.Resolve<IShipmentService>();
            _currencyService = EngineContext.Current.Resolve<ICurrencyService>();
            _currencySettings = EngineContext.Current.Resolve<CurrencySettings>();
            _measureService = EngineContext.Current.Resolve<IMeasureService>();
            _measureSettings = EngineContext.Current.Resolve<MeasureSettings>();
            _cacheManager = EngineContext.Current.Resolve<ICacheManager>();
            _dateTimeHelper = EngineContext.Current.Resolve<IDateTimeHelper>();
            _discountService = EngineContext.Current.Resolve<IDiscountService>();
            _productAttributeService = EngineContext.Current.Resolve<IProductAttributeService>();
            _backInStockSubscriptionService = EngineContext.Current.Resolve<IBackInStockSubscriptionService>();
            _shoppingCartService = EngineContext.Current.Resolve<IShoppingCartService>();
            _productAttributeFormatter = EngineContext.Current.Resolve<IProductAttributeFormatter>();
            _productAttributeParser = EngineContext.Current.Resolve<IProductAttributeParser>();
            _downloadService = EngineContext.Current.Resolve<IDownloadService>();
            _settingService = EngineContext.Current.Resolve<ISettingService>();
            _taxSettings = EngineContext.Current.Resolve<TaxSettings>();
            _vendorSettings = EngineContext.Current.Resolve<VendorSettings>();


        }
        public ProductScrapeHelper(IProductService productService,
            IProductTemplateService productTemplateService,
            ICategoryService categoryService,
            IManufacturerService manufacturerService,
            ICustomerService customerService,
            IUrlRecordService urlRecordService,
            IWorkContext workContext,
            ILanguageService languageService,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            ISpecificationAttributeService specificationAttributeService,
            IPictureService pictureService,
            ITaxCategoryService taxCategoryService,
            IProductTagService productTagService,
            ICopyProductService copyProductService,
            IPdfService pdfService,
            IExportManager exportManager,
            IImportManager importManager,
            ICustomerActivityService customerActivityService,
            IPermissionService permissionService,
            IAclService aclService,
            IStoreService storeService,
            IOrderService orderService,
            IStoreMappingService storeMappingService,
            IVendorService vendorService,
            IDateRangeService dateRangeService,
            IShippingService shippingService,
            IShipmentService shipmentService,
            ICurrencyService currencyService,
            CurrencySettings currencySettings,
            IMeasureService measureService,
            MeasureSettings measureSettings,
            ICacheManager cacheManager,
            IDateTimeHelper dateTimeHelper,
            IDiscountService discountService,
            IProductAttributeService productAttributeService,
            IBackInStockSubscriptionService backInStockSubscriptionService,
            IShoppingCartService shoppingCartService,
            IProductAttributeFormatter productAttributeFormatter,
            IProductAttributeParser productAttributeParser,
            IDownloadService downloadService,
            ISettingService settingService,
            TaxSettings taxSettings,
            VendorSettings vendorSettings)
        {
            this._productService = productService;
            this._productTemplateService = productTemplateService;
            this._categoryService = categoryService;
            this._manufacturerService = manufacturerService;
            this._customerService = customerService;
            this._urlRecordService = urlRecordService;
            this._workContext = workContext;
            this._languageService = languageService;
            this._localizationService = localizationService;
            this._localizedEntityService = localizedEntityService;
            this._specificationAttributeService = specificationAttributeService;
            this._pictureService = pictureService;
            this._taxCategoryService = taxCategoryService;
            this._productTagService = productTagService;
            this._copyProductService = copyProductService;
            this._pdfService = pdfService;
            this._exportManager = exportManager;
            this._importManager = importManager;
            this._customerActivityService = customerActivityService;
            this._permissionService = permissionService;
            this._aclService = aclService;
            this._storeService = storeService;
            this._orderService = orderService;
            this._storeMappingService = storeMappingService;
            this._vendorService = vendorService;
            this._dateRangeService = dateRangeService;
            this._shippingService = shippingService;
            this._shipmentService = shipmentService;
            this._currencyService = currencyService;
            this._currencySettings = currencySettings;
            this._measureService = measureService;
            this._measureSettings = measureSettings;
            this._cacheManager = cacheManager;
            this._dateTimeHelper = dateTimeHelper;
            this._discountService = discountService;
            this._productAttributeService = productAttributeService;
            this._backInStockSubscriptionService = backInStockSubscriptionService;
            this._shoppingCartService = shoppingCartService;
            this._productAttributeFormatter = productAttributeFormatter;
            this._productAttributeParser = productAttributeParser;
            this._downloadService = downloadService;
            this._settingService = settingService;
            this._taxSettings = taxSettings;
            this._vendorSettings = vendorSettings;

           
        }
        public Product createParentProduct(string key, Product parentProd, Product prod, HtmlNode node, List<string> smallSize, List<string> bigSize)
        {
             Product product = new Product();

            var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n","").Trim();

            foreach (var pic in prod.ProductPictures)
            {
                var picnew = new ProductPicture();
                picnew.PictureId = pic.PictureId;
                picnew.DisplayOrder = 0;
                product.ProductPictures.Add(picnew);

            }
            string name = desc;
            var sizeIndex = name.ToLower().IndexOf(smallSize.FirstOrDefault());
            name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            string sizef = string.Empty;
            var attss = node.QuerySelectorAll("div#spectable td");
            if (attss.Count > 1)
            {
                sizef = attss[1].InnerText.ToLower().Replace("&nbsp;", "").Replace("in", Convert.ToChar(34).ToString()).Replace(" ", "");
            }
            else
            {
                sizef = name.Substring(name.IndexOf(" ") + 1, name.IndexOf(Convert.ToChar(34)) - name.IndexOf(" "));

            }
            string sDecs;
            if (name.IndexOf(Convert.ToChar(34)) > -1)
            {
                sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
            }
            else
            {
                sDecs = name.Substring(name.IndexOf(" ") + 1);

            }
            //string sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            string newname = sizef + " " + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);
            var options = _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttribute(4);
            _specificationAttributeService.InsertSpecificationAttributeOption(new SpecificationAttributeOption() { Name = "mna", SpecificationAttributeId = 4 });
            product.Name = newname;
            product.ShortDescription = name.Substring(0, name.IndexOf("-")).ToUpper() + " Quality... " + sizef.ToUpper() + " inner diameter " + sDecs;
            product.FullDescription = prod.FullDescription;
            product.ProductType = ProductType.GroupedProduct;

            product.DistributorPartNumber = "";
            product.DistributorPageUrl = "";




            product.CreatedOnUtc = DateTime.UtcNow;
            product.UpdatedOnUtc = DateTime.UtcNow;
            product.AllowCustomerReviews = true;
            product.IsShipEnabled = true;
            product.Published = true;
            product.VisibleIndividually = false;
            product.ViewableIndividually = true;
            foreach (var cat in prod.ProductCategories)
            {
                var newCat = new ProductCategory();
                newCat.DisplayOrder = cat.DisplayOrder;
                newCat.CategoryId = cat.CategoryId;


                product.ProductCategories.Add(newCat);
            }
            //add categories
            foreach (var cat in prod.ProductManufacturers)
            {
                var newCat = new ProductManufacturer();
                newCat.ManufacturerId = cat.ManufacturerId;
                newCat.DisplayOrder = cat.DisplayOrder;


                product.ProductManufacturers.Add(newCat);
            }
            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;
           
            foreach (var att in prod.ProductSpecificationAttributes)
            {
                // att.Id = 0;
                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                newCat.AttributeTypeId = att.AttributeTypeId;
                newCat.CustomValue = att.CustomValue;
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                product.ProductSpecificationAttributes.Add(newCat);
            }

            var newCatAtt = new ProductAttributeMapping();
            newCatAtt.AttributeControlTypeId = 2;
            newCatAtt.IsRequired = true;
            newCatAtt.ProductAttributeId = 1;

            newCatAtt.TextPrompt = "Unit";
            newCatAtt.DisplayOrder = 0;
            product.ProductAttributeMappings.Add(newCatAtt);
            product.ParentGroupedProductId = parentProd.Id;
            
            _productService.InsertProduct(product);
            _productService.UpdateHasDiscountsApplied(product);
            string seName = product.ValidateSeName("", product.Name, true);
            _urlRecordService.SaveSlug(product, seName, 0);

            return product;
        }

        public Product createProduct(string url, Product parentProd, Product prod, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, string smalllabel, string biglabel, string unitlabel, string unitLabel, string appender, string sizer, string bigSizer)
        {
            var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n", "").Trim();
            var attss = node.QuerySelectorAll("div#spectable td");
            Product product = new Product();
            foreach (var pic in prod.ProductPictures)
            {
                var picnew = new ProductPicture();
                picnew.PictureId = pic.PictureId;
                picnew.DisplayOrder = 0;
                product.ProductPictures.Add(picnew);

            }
            string name = desc;
            var sizeIndex = name.ToLower().IndexOf(smallSize.FirstOrDefault());
            
            if (sizeIndex > -1)
            {
                sizer = smalllabel;
                bigSizer = biglabel;
                unitLabel = unitlabel;
                appender = smallSize.FirstOrDefault();
            }
            name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "").Replace(" 12ft-6in", "").Replace(" x ", " ");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            string sizef = string.Empty;
            if (attss.Count > 1)
            {
                sizef = attss[1].InnerText.ToLower().Replace("&nbsp;", "").Replace("in", Convert.ToChar(34).ToString()).Replace(" ", "");
            }
            else
            {
                sizef = name.Substring(name.IndexOf(" ") + 1, name.IndexOf(Convert.ToChar(34)) - name.IndexOf(" "));

            }
            string sDecs;
            if (name.IndexOf(Convert.ToChar(34)) > -1)
            {
                sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
            }
            else
            {
                sDecs = name.Substring(name.IndexOf(" ") + 1);

            }
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

            product.Name = newname;
            product.ShortDescription = bigSizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " Quality... " + sizef.ToUpper() + " inner diameter " + sDecs;




            product.FullDescription = prod.FullDescription;
            product.ProductType = ProductType.SimpleProduct;

            int partnumber = 0;
            var partNods = node.QuerySelectorAll("div.product-form input").Where(c => c.Attributes["name"] != null).ToDictionary(x => x.Attributes["name"].Value.ToLower(), x => x);
            if (partNods.ContainsKey("addpnum0"))
            {
                product.DistributorPartNumber = partNods["addpnum0"].Attributes["value"].Value.Trim();
            }
            product.DistributorPageUrl = url;
            product.Sku = node.QuerySelector("div#product h1").InnerText.ToUpper();
            string skutext = node.QuerySelectorAll("div.description-box p")[1].InnerText;
            product.UPC = skutext.Substring(skutext.IndexOf(";") + 1).ToUpper();
            HtmlNode nod1 = node.QuerySelector("div.price-box");
            string price = nod1.ChildNodes[1].InnerText;
            price = price.Substring(price.IndexOf("$") + 1);
            price = price.Substring(0, (price.IndexOf("&nbsp")));
            string cost = string.Empty;
            if (nod1.ChildNodes[4].ChildNodes.Count > 2)
            {
                cost = nod1.ChildNodes[4].ChildNodes[3].InnerText;
                cost = cost.Substring(1, cost.IndexOf("&nbsp") - 1);
            }
            else
            {
                cost = nod1.ChildNodes[4].ChildNodes[1].InnerText;
                cost = cost.Substring(cost.IndexOf("$") + 1);
                cost = cost.Substring(0, (cost.IndexOf("&nbsp")));

            }
            Decimal costCur;
            if (Decimal.TryParse(cost, out costCur))
            {
                // costCur = costCur * costDifRatio;
            }
            Decimal priceCur;
            if (Decimal.TryParse(price, out priceCur))
            {

            }
            product.Price = priceCur;
            product.PriceUnitLabel = unitLabel;
            product.ProductCost = costCur;
            product.CreatedOnUtc = DateTime.UtcNow;
            product.UpdatedOnUtc = DateTime.UtcNow;
            product.AllowCustomerReviews = true;
            product.IsShipEnabled = true;
            product.Published = true;
            product.ViewableIndividually = true;
            product.OrderMinimumQuantity = prod.OrderMinimumQuantity;
            product.OrderMaximumQuantity = prod.OrderMaximumQuantity;
            foreach (var cat in prod.ProductCategories)
            {
                var newCat = new ProductCategory();
                newCat.DisplayOrder = cat.DisplayOrder;
                newCat.CategoryId = cat.CategoryId;


                product.ProductCategories.Add(newCat);
            }
            //add categories
            foreach (var cat in prod.ProductManufacturers)
            {
                var newCat = new ProductManufacturer();
                newCat.ManufacturerId = cat.ManufacturerId;
                newCat.DisplayOrder = cat.DisplayOrder;


                product.ProductManufacturers.Add(newCat);
            }
            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            foreach (var att in prod.ProductSpecificationAttributes)
            {
                // att.Id = 0;
                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                newCat.AttributeTypeId = att.AttributeTypeId;
                newCat.CustomValue = att.CustomValue;
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                product.ProductSpecificationAttributes.Add(newCat);
            }


            product.ParentGroupedProductId = parentProd.Id;
            _productService.InsertProduct(product);
            //_productService.UpdateProduct(product);
            _productService.UpdateHasDiscountsApplied(product);
            string seName = product.ValidateSeName("", product.Name, true);
            _urlRecordService.SaveSlug(product, seName, 0);

            return product;
        }

        public Product makeCopyProduct(string url, Product parentProd, Product prod, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, string smalllabel, string biglabel, string unitlabel)
        {
             var attss = node.QuerySelectorAll("div#spectable td");
            Product product = new Product();
            foreach (var pic in prod.ProductPictures)
            {
                var picnew = new ProductPicture();
                picnew.PictureId = pic.PictureId;
                picnew.DisplayOrder = 0;
                product.ProductPictures.Add(picnew);

            }
            string name = node.InnerText;
            var sizeIndex = name.ToLower().IndexOf(smallSize.FirstOrDefault());
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
           // if (sizeIndex > -1)
           // {
                sizer = smalllabel;
                bigSizer = biglabel;
                unitLabel = unitlabel;
                appender = smallSize.FirstOrDefault();
           // }
            name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "").Replace(" 12ft-6in", "");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            string sizef = string.Empty;
            if (attss.Count > 1)
            {
                sizef = attss[1].InnerText.ToLower().Replace("&nbsp;", "").Replace("in", Convert.ToChar(34).ToString()).Replace(" ", "");
            }
            else
            {
                sizef = name.Substring(name.IndexOf(" ") + 1, name.IndexOf(Convert.ToChar(34)) - name.IndexOf(" "));

            }
            string sDecs;
            if (name.IndexOf(Convert.ToChar(34)) > -1)
            {
                sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
            }
            else
            {
                sDecs = name.Substring(name.IndexOf(" ") + 1);

            }
            //string sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

            product.Name = newname;
            product.ShortDescription = bigSizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " Quality... " + sizef.ToUpper() + " inner diameter " + sDecs;




            product.FullDescription = prod.FullDescription;
            product.ProductType = ProductType.SimpleProduct;

            int partnumber = 0;
            var partNods = node.QuerySelectorAll("div.product-form input").Where(c => c.Attributes["name"] != null).ToDictionary(x => x.Attributes["name"].Value.ToLower(), x => x);
            if (partNods.ContainsKey("addpnum0"))
            {
                product.DistributorPartNumber = partNods["addpnum0"].Attributes["value"].Value.Trim();
            }
            product.Sku = node.QuerySelector("div#product h1").InnerText.ToUpper();
            string skutext = node.QuerySelectorAll("div.description-box p")[1].InnerText;
            product.UPC = skutext.Substring(skutext.IndexOf(";") + 1).ToUpper();
            HtmlNode nod1 = node.QuerySelector("div.price-box");
            string price = nod1.ChildNodes[1].InnerText;
            price = price.Substring(price.IndexOf("$") + 1);
            price = price.Substring(0, (price.IndexOf("&nbsp")));
            string cost = string.Empty;
            if (nod1.ChildNodes[4].ChildNodes.Count > 2)
            {
                cost = nod1.ChildNodes[4].ChildNodes[3].InnerText;
                cost = cost.Substring(1, cost.IndexOf("&nbsp") - 1);
            }
            else
            {
                cost = nod1.ChildNodes[4].ChildNodes[1].InnerText;
                cost = cost.Substring(cost.IndexOf("$") + 1);
                cost = cost.Substring(0, (cost.IndexOf("&nbsp")));

            }
            Decimal costCur;
            if (Decimal.TryParse(cost, out costCur))
            {
                // costCur = costCur * costDifRatio;
            }
            Decimal priceCur;
            if (Decimal.TryParse(price, out priceCur))
            {

            }
            product.Price = priceCur;
            product.PriceUnitLabel = unitLabel;
            product.ProductCost = costCur;
            product.CreatedOnUtc = DateTime.UtcNow;
            product.UpdatedOnUtc = DateTime.UtcNow;
            product.AllowCustomerReviews = true;
            product.IsShipEnabled = true;
            product.Published = true;
            product.ViewableIndividually = true;
            product.OrderMinimumQuantity = prod.OrderMinimumQuantity;
            product.OrderMaximumQuantity = prod.OrderMaximumQuantity;
            foreach (var cat in prod.ProductCategories)
            {
                var newCat = new ProductCategory();
                newCat.DisplayOrder = cat.DisplayOrder;
                newCat.CategoryId = cat.CategoryId;


                product.ProductCategories.Add(newCat);
            }
            //add categories
            foreach (var cat in prod.ProductManufacturers)
            {
                var newCat = new ProductManufacturer();
                newCat.ManufacturerId = cat.ManufacturerId;
                newCat.DisplayOrder = cat.DisplayOrder;


                product.ProductManufacturers.Add(newCat);
            }
            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            foreach (var att in prod.ProductSpecificationAttributes)
            {
                // att.Id = 0;
                
                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                newCat.AttributeTypeId = att.AttributeTypeId;
                newCat.CustomValue = att.CustomValue;
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                product.ProductSpecificationAttributes.Add(newCat);
            }


            product.ParentGroupedProductId = parentProd.Id;
            _productService.InsertProduct(product);
            //_productService.UpdateProduct(product);
            _productService.UpdateHasDiscountsApplied(product);
            string seName = product.ValidateSeName("", product.Name, true);
            _urlRecordService.SaveSlug(product, seName, 0);

            return product;
        }
        public void addAssociaterProduct(Product associatedProduct, Product parentProduct, string bigLabel)
        {
            //var map = parentProduct.ProductAttributeMappings;
            //var mapat = map.ToList()[0].ProductAttributeValues.Count()
            if (parentProduct.ProductAttributeMappings.ToList().Count > 0)
            {
                var prodval = new ProductAttributeValue();
                prodval.AssociatedProductId = associatedProduct.Id;
                prodval.AttributeValueTypeId = 10;
                prodval.Quantity = 1;
                prodval.DisplayOrder = parentProduct.ProductAttributeMappings.ToList()[0].ProductAttributeValues.Count();
                prodval.IsPreSelected = parentProduct.ProductAttributeMappings.ToList()[0].ProductAttributeValues.Count() == 0;
                prodval.Name = parentProduct.ProductAttributeMappings.ToList()[0].ProductAttributeValues.Count() == 0 ? "per foot" : bigLabel;
                prodval.ProductAttributeMappingId = parentProduct.ProductAttributeMappings.ToList()[0].Id;
                _productAttributeService.InsertProductAttributeValue(prodval);
                parentProduct.ProductAttributeMappings.ToList()[0].ProductAttributeValues.Add(prodval);
                _productAttributeService.UpdateProductAttributeMapping(parentProduct.ProductAttributeMappings.ToList()[0]);
              //  _productService.UpdateProduct(parentProduct);
            }
        }
        public int ScrapeProduct(HtmlNode nodes, string exception, string smallSize, string bigSize, string smalllabel, string biglabel, string unitlabel)
        {
           Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
           Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 394;
            int sampleId = 395;
            var grandParent = _productService.GetProductById(grandParentId);
            var sampleProduct = _productService.GetProductById(sampleId);

            /*
            foreach (var nod in nodes)
            {
                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    if (!parentNodeDic.ContainsKey(nod.InnerText.ToLower().Substring(0, 8)))
                    {
                        var holder = new TempProdHolder();
                        holder.node = nod;
                        //createProduct(sampleProduct, nod);
                        parentNodeDic.Add(nod.InnerText.ToLower().Substring(0, 8), holder);
                    }

                }

            }
            foreach (var nod in nodes)
            {
                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    if (parentNodeDic.ContainsKey(nod.InnerText.ToLower().Substring(0, 8)))
                    {
                        if (!parentNodeDic[nod.InnerText.ToLower().Substring(0, 8)].nodeDic.ContainsKey(nod.InnerText.ToLower()))
                        {
                            parentNodeDic[nod.InnerText.ToLower().Substring(0, 8)].nodeDic.Add(nod.InnerText.ToLower(), nod);
                        }
                    }

                }
            }
            foreach(TempProdHolder nody in parentNodeDic.Values.ToList())
            {
                var nodeDicKeysSorted = nody.nodeDic.Keys.OrderBy(k => k).ToList();
                var parentProduct = createParentProduct(grandParent, sampleProduct, nody.nodeDic[nodeDicKeysSorted[0]], smallSize, bigSize);
                foreach(var keyo in nodeDicKeysSorted)
                {
                    var associatedProduct = createProduct(parentProduct, sampleProduct, nody.nodeDic[keyo], smallSize, bigSize, smalllabel, biglabel, unitlabel);
                    addAssociaterProduct(associatedProduct, parentProduct);
                    var associatedProduct2 = makeCopyProduct(parentProduct, sampleProduct, nody.nodeDic[keyo], smallSize, bigSize, smalllabel, biglabel, unitlabel);
                    addAssociaterProduct(associatedProduct2, parentProduct);
                }
            }
            */

            return 0;// nodes.Count;
        }

        public int ScrapeProducts(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 186;
            int sampleId = 192;
            var grandParent = _productService.GetProductById(grandParentId);
            var sampleProduct = _productService.GetProductById(sampleId);
           // var nod = nodes[0];
            foreach (var nod in nodes)
            {
                
               
                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    var weby = new HtmlWeb();
                    try
                    {
                        var itemdoc = weby.Load("https://www.greenlinehose.com/" + nod.Attributes["href"].Value);
                        var productNode = itemdoc.DocumentNode.QuerySelector("div#product");
                        if (productNode != null)
                        {
                            var prodTitle = productNode.QuerySelector("h1").InnerText.Replace("&nbsp;","").Trim();
                            string newProdTitle = prodTitle.Trim();
                            if (prodTitle.ToLower().IndexOf("x") > -1)
                            {
                                newProdTitle = prodTitle.Substring(0, prodTitle.ToLower().IndexOf("x")).Trim();
                            }
                            //prodTitle = prodTitle.Substring(1, prodTitle.IndexOf("&nbsp") - 1);
                            if (!parentNodeDic.ContainsKey(newProdTitle))
                            {
                                var holder = new TempProdHolder();
                               // holder.node = productNode;
                                if (!holder.nodeDic.ContainsKey(prodTitle))
                                {
                                    var childHolder = new TempChildProdHolder();
                                    childHolder.node = productNode;
                                    childHolder.url = "https://www.greenlinehose.com/" + nod.Attributes["href"].Value;
                                    holder.nodeDic.Add(prodTitle, childHolder);
                                }
                                parentNodeDic.Add(newProdTitle, holder);
                            }
                            else
                            {
                                if (!parentNodeDic[newProdTitle].nodeDic.ContainsKey(prodTitle))
                                {
                                    var childHolder = new TempChildProdHolder();
                                    childHolder.node = productNode;
                                    childHolder.url = "https://www.greenlinehose.com/" + nod.Attributes["href"].Value;
                                    parentNodeDic[newProdTitle].nodeDic.Add(prodTitle, childHolder);
                                }
                            }
                            if (prodTitle.ToLower().IndexOf("x") < 0)
                            {
                                parentNodeDic[newProdTitle].node = productNode;
                            }
                        }
                        else
                        {
                            throw new Exception("");
                        }
                    }
                    catch (Exception x)
                    {
                        var exstr = x.Message;

                    }
               }
            }
            var cnt = parentNodeDic.Count;
            
                var nodeDicKeysSorted = parentNodeDic.Keys.ToList();
                foreach (var keyo in nodeDicKeysSorted)
                {
                    ProcessList(keyo, parentNodeDic[keyo], grandParent, sampleProduct, smallSize, bigSize, smalllabel, biglabel, unitlabel);
                }
         

            return nodes.Count;
        }

          public int ScrapeProducts2(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {

            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 511;
            int sampleId = 512;
            var grandParent = _productService.GetProductById(grandParentId);
            var sampleProduct = _productService.GetProductById(sampleId);
            nodes = nodes.Take(3).Select(x => x).ToList();
            // var nod = nodes[0];
            foreach (var nod in nodes)
            {


                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    var weby = new HtmlWeb();
                    try
                    {
                        var itemdoc = weby.Load("https://www.greenlinehose.com/" + nod.Attributes["href"].Value);
                        var productNode = itemdoc.DocumentNode.QuerySelector("div#product");
                        if (productNode != null)
                        {
                            var prodTitle = productNode.QuerySelector("h1").InnerText.Replace("&nbsp;", "").Trim();
                            string newProdTitle = prodTitle.Trim();
                            if (prodTitle.ToLower().IndexOf("x") > -1)
                            {
                                newProdTitle = prodTitle.Substring(0, prodTitle.ToLower().IndexOf("x")).Trim();
                            }
                            //prodTitle = prodTitle.Substring(1, prodTitle.IndexOf("&nbsp") - 1);
                            if (!parentNodeDic.ContainsKey("https://www.greenlinehose.com/" + nod.Attributes["href"].Value))
                            {
                                var holder = new TempProdHolder();
                                // holder.node = productNode;
                               
                                parentNodeDic.Add("https://www.greenlinehose.com/" + nod.Attributes["href"].Value, holder);
                            }
                            
                            if (prodTitle.ToLower().IndexOf("x") < 0)
                            {
                                parentNodeDic["https://www.greenlinehose.com/" + nod.Attributes["href"].Value].node = productNode;
                            }
                        }
                        else
                        {
                            throw new Exception("");
                        }
                    }
                    catch (Exception x)
                    {
                        var exstr = x.Message;

                    }
                }
            }
            var cnt = parentNodeDic.Count;

            var nodeDicKeysSorted = parentNodeDic.Keys.ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                ProcessList2(keyo, parentNodeDic[keyo], grandParent, sampleProduct, smallSize, bigSize, smalllabel, biglabel, unitlabel);
            }


            return nodes.Count;
          
        }

        public void ProcessList(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var parentProduct = createParentProduct(key, grandParent, sampleProduct, holder.node, smallSize, bigSize);
            var nodeDicKeysSorted = holder.nodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                var associatedProduct = createProduct(holder.nodeDic[keyo].url, parentProduct, sampleProduct, holder.nodeDic[keyo].node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
                addAssociaterProduct(associatedProduct, parentProduct, unitlabel);

            }
        }

        public void ProcessList2(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var parentProduct = createParentProduct(key, grandParent, sampleProduct, holder.node, smallSize, bigSize);
            var associatedProduct = createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
            addAssociaterProduct(associatedProduct, parentProduct, unitlabel);
            var associatedProduct2 = createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, "per 50 feet length", "per 50 feet length", "X50", " X 50' ", " 50 feet length - ");
            addAssociaterProduct(associatedProduct2, parentProduct, "per 50 feet length");
             var associatedProduct3 = createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, "per 300 feet length", "per 300 feet length", "X300", " X 300' ", " 300 feet length - ");
            addAssociaterProduct(associatedProduct3, parentProduct, "per 300 feet length");

           

            /* var nodeDicKeysSorted = nody.nodeDic.Keys.OrderBy(k => k).ToList();
                 var parentProduct = createParentProduct(grandParent, sampleProduct, nody.nodeDic[nodeDicKeysSorted[0]], smallSize, bigSize);
                 foreach (var keyo in nodeDicKeysSorted)
                 {
                     var associatedProduct = createProduct(parentProduct, sampleProduct, nody.nodeDic[keyo], smallSize, bigSize, smalllabel, biglabel, unitlabel);
                     addAssociaterProduct(associatedProduct, parentProduct, unitlabel);
                     var associatedProduct2 = makeCopyProduct(parentProduct, sampleProduct, nody.nodeDic[keyo], smallSize, bigSize, smalllabel, biglabel, unitlabel);
                     addAssociaterProduct(associatedProduct2, parentProduct, unitlabel);
                 }*/

        }
        public int fixUrls()
        {
            int[] arr = new int[243 - 170];
            for(int i = 170;i < 243; i++)
            {
                arr[i - 170] = i;
            }

            int ret = 0;
            var prods = _productService.GetProductsByIds(arr);
            foreach(var prod in prods)
            {
                string seName = prod.ValidateSeName("", prod.Name, true);
                _urlRecordService.SaveSlug(prod, seName, 0);

            }

            return ret;

        }
    }
}