using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

using System.Globalization;

using HtmlAgilityPack;
using HapCss;
using System.Text.RegularExpressions;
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
using System.Threading.Tasks;

namespace Nop.Web
{

    public class priceholder
    {
        public decimal totalcost { get; set; }
        public decimal unitcost { get; set; }
        public string cost { get; set; }
        public int quantity { get; set; }
        public decimal unitprice { get; set; }
        public decimal totalprice { get; set; }
        public bool isSingleProduct { get; set; }
    }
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

    public class labelHolder
    {
        public string smallNameUnitLabel{ get; set; }
        public string shortDescriptionUnitLabel { get; set; }
        public string skuAppender { get; set; }

        public string unitLabel { get; set; }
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
       // private readonly ICacheManager _cacheManager;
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
           // _cacheManager = EngineContext.Current.Resolve<ICacheManager>();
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
            //ICacheManager cacheManager,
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
            //this._cacheManager = cacheManager;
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
        private Dictionary<string, string> getAttributeValues(HtmlNode node)
        {
            Dictionary<string, string> vals = new Dictionary<string, string>();
            var attss = node.QuerySelectorAll("div#spectable tr");
           // attss = attss.Skip(3).ToList();
            foreach (var att in attss)
            {
                var tds = att.QuerySelectorAll("td");
                if (tds.Count() == 2)
                {
                    if (!vals.ContainsKey(tds[0].InnerText.Replace("&nbsp;", "").Substring(0, tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") > -1 ? tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") : tds[0].InnerText.Replace("&nbsp;", "").Length).ToLower().Trim()))
                    {
                        vals.Add(tds[0].InnerText.Replace("&nbsp;", "").Substring(0, tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") > -1 ? tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") : tds[0].InnerText.Replace("&nbsp;", "").Length).ToLower().Trim(), tds[1].InnerText.Replace("&nbsp;", "").Replace("-", " ").Replace(" in", "\"").ToLower().Trim());
                    }
                    else 
                    {
                        int i = 1;
                        while(vals.ContainsKey((tds[0].InnerText.Replace("&nbsp;", "").Substring(0, tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") > -1 ? tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") : tds[0].InnerText.Replace("&nbsp;", "").Length).ToLower().Trim()) + i.ToString()))
                        {
                            i++;
                        }
                        vals.Add(
                            (tds[0].InnerText.Replace("&nbsp;", "").Substring(0, tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") > -1 ? tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") : tds[0].InnerText.Replace("&nbsp;", "").Length).ToLower().Trim()) + i.ToString(), 
                            tds[1].InnerText.Replace("&nbsp;", "").Replace("-", " ").Replace(" in", "\"").ToLower().Trim());
                    }
                }
            }
            if (vals.ContainsKey("weight"))
            {
                vals["weight"] = vals["weight"] + " lb";
            }
            return vals;
        }
        public async Task<Product> createParentProduct(string key, Product parentProd, Product prod, List<RelatedProduct> relatedproducts, List<CrossSellProduct> crosssellprods, HtmlNode node, List<string> smallSize, List<string> bigSize)
        {
            Product product = new Product();

            // var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n", "").Trim();


         

            var tdesc = getFullDescriptionFromNode(node);

            var vals = getAttributeValues(node);
            string reducesize = string.Empty;

            string hoselenght = string.Empty;
            string innerDiameter = string.Empty;

            if (vals.ContainsKey("minimum"))
            {
                innerDiameter = vals["minimum"];

            }
            if (vals.ContainsKey("pipe"))
            {
                reducesize = vals["pipe"];

            }
            if (vals.ContainsKey("assembly1"))
            {
                hoselenght = vals["assembly1"];

            }
           // if (string.IsNullOrEmpty(innerDiameter))
           //     innerDiameter = "1/2\"";

            string tname = tdesc;
            string name = tdesc;
            var sizeIndex = name.ToLower().IndexOf(smallSize.FirstOrDefault());
            name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "");
            var odstr = name.ToLower().Substring(name.IndexOf(" x ") + 3);
            odstr = odstr.Substring(0, odstr.IndexOf("\"") + 1);

            string tDecs;
            if (tname.IndexOf(Convert.ToChar(34)) > -1)
            // if (name.ToLower().IndexOf("20ft") > -1)
            {
                tDecs = tname.Substring(tname.IndexOf(Convert.ToChar(34)) + 2);
                //  tDecs = name.Substring(name.ToLower().IndexOf("20ft") + 6);
            }
            else
            {
                tDecs = tname.Substring(tname.IndexOf(" ") + 1);
            }
           // string shortProdCode = tname.Substring(0, tname.IndexOf("-")).ToUpper();
            string shortProdCode = node.QuerySelector("h1").InnerText.Substring(0, node.QuerySelector("h1").InnerText.IndexOf("-")).ToUpper();

            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            //string sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            // TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            // string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

            // product.Name = newname;
            tdesc = tdesc.Replace(" - ", " mm - ");
            //string newname = string.Format("{0} {1} ", innerDiameter, shortProdCode) + myTI.ToTitleCase(tDecs.ToLower());
            string newname = string.Format("{0} ", shortProdCode) + myTI.ToTitleCase(tDecs.ToLower()).Replace(" Mm ", " mm ");
            //string newname = string.Format("{0} X {2} {1} ", innerDiameter, shortProdCode, reducesize) + myTI.ToTitleCase(tDecs.ToLower());// + " Elbow";
            // TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            // string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

            // product.Name = newname;
            //string sdesc = string.Format("{0} Quality... {1} nominal size ", shortProdCode, innerDiameter) + tDecs.ToLower();
            string sdesc = string.Format("{0} Quality... ", shortProdCode) + tDecs.ToLower();
            //string sdesc = string.Format("{0} Quality... {1} hose size {2} pipe size ", shortProdCode, innerDiameter, reducesize) + tDecs.ToLower();// + " elbow";

            product.Name = newname;
            product.ShortDescription = sdesc;
            product.FullDescription = prod.FullDescription;
            product.ProductType = ProductType.GroupedProduct;
            product.ProductTemplateId = 6;

            product.DistributorPartNumber = "";
            product.DistributorPageUrl = "";


            

            product.CreatedOnUtc = DateTime.UtcNow;
            product.UpdatedOnUtc = DateTime.UtcNow;
            product.AllowCustomerReviews = true;
            product.IsShipEnabled = true;
            product.Published = true;
            product.VisibleIndividually = false;
            product.ViewableIndividually = true;
            product.ParentGroupedProductId = parentProd.Id;
            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            await _productService.InsertProductAsync(product);
            var originalNewPictureIdentifiers = new Dictionary<int, int>();

            foreach (var productPicture in await _productService.GetProductPicturesByProductIdAsync(prod.Id))
            {
                await _productService.InsertProductPictureAsync(new ProductPicture
                {
                    ProductId = product.Id,
                    PictureId = productPicture.PictureId,
                    DisplayOrder = productPicture.DisplayOrder
                });
                originalNewPictureIdentifiers.Add(productPicture.PictureId, productPicture.Id);
            }
            foreach (var productCategory in await _categoryService.GetProductCategoriesByProductIdAsync(prod.Id, showHidden: true))
            {
                var productCategoryCopy = new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = productCategory.CategoryId,
                    IsFeaturedProduct = productCategory.IsFeaturedProduct,
                    DisplayOrder = productCategory.DisplayOrder
                };

                await _categoryService.InsertProductCategoryAsync(productCategoryCopy);
            }
            foreach (var productManufacturers in await _manufacturerService.GetProductManufacturersByProductIdAsync(prod.Id, true))
            {
                var productManufacturerCopy = new ProductManufacturer
                {
                    ProductId = product.Id,
                    ManufacturerId = productManufacturers.ManufacturerId,
                    IsFeaturedProduct = productManufacturers.IsFeaturedProduct,
                    DisplayOrder = productManufacturers.DisplayOrder
                };

                await _manufacturerService.InsertProductManufacturerAsync(productManufacturerCopy);
            }

          
           

            var attributeMapings = getAttributesMappings();
            foreach (var att in await _specificationAttributeService.GetProductSpecificationAttributesAsync(prod.Id))
            {

                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                // newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                //  newCat.AttributeTypeId = att.AttributeTypeId;

                //  newCat.CustomValue = att.CustomValue;

                if (attributeMapings.ContainsKey(att.Id) && vals.ContainsKey(attributeMapings[att.Id]))
                {
                    string attValue = vals[attributeMapings[att.Id]];

                    var SpecificationAttributeId = att.SpecificationAttributeOptionId;
                    newCat.AttributeTypeId = 0;

                    var options = await _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(SpecificationAttributeId);
                    var option = options.Where(o => o.Name.ToLower() == attValue).FirstOrDefault();
                    if (option != null && option.Id != 0)
                    {
                        newCat.SpecificationAttributeOptionId = option.Id;
                    }
                    else
                    {
                        SpecificationAttributeOption neewoption = new SpecificationAttributeOption();
                        neewoption.Name = attValue;// sizef;
                        neewoption.SpecificationAttributeId = SpecificationAttributeId;
                        await _specificationAttributeService.InsertSpecificationAttributeOptionAsync(neewoption);
                        if (neewoption.Id != 0)
                        {
                            newCat.SpecificationAttributeOptionId = neewoption.Id;
                            //  _specificationAttributeService.UpdateProductSpecificationAttribute(newCat);
                        }

                    }

                }
                else
                {
                    newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                    newCat.AttributeTypeId = att.AttributeTypeId;
                    newCat.CustomValue = att.CustomValue;


                }
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                // newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                 await _specificationAttributeService.InsertProductSpecificationAttributeAsync(newCat);
            }


            /* var newCatAtt = new ProductAttributeMapping();
             newCatAtt.AttributeControlTypeId = 2;
             newCatAtt.IsRequired = true;
             newCatAtt.ProductAttributeId = 1;

             newCatAtt.TextPrompt = "Unit";
             newCatAtt.DisplayOrder = 0;
             product.ProductAttributeMappings.Add(newCatAtt);*/
            foreach (var relatedProduct in await _productService.GetRelatedProductsByProductId1Async(prod.Id, true))
                await _productService.InsertRelatedProductAsync(
                    new RelatedProduct
                    {
                        ProductId1 = product.Id,
                        ProductId2 = relatedProduct.ProductId2,
                        DisplayOrder = relatedProduct.DisplayOrder
                    });

            foreach (var csProduct in await _productService.GetCrossSellProductsByProductId1Async(prod.Id, true))
                await _productService.InsertCrossSellProductAsync(
                    new CrossSellProduct
                    {
                        ProductId1 = product.Id,
                        ProductId2 = csProduct.ProductId2
                    });

             await _productService.UpdateHasDiscountsAppliedAsync(product);
            await _urlRecordService.SaveSlugAsync(product, await _urlRecordService.ValidateSeNameAsync(product, string.Empty, product.Name, true), 0);
            return product;
        }
        private Dictionary<int, string> getAttributesMappings()
        {
            Dictionary<int, string> attmaps = new Dictionary<int, string>();
            attmaps.Add(18052, "maximum");
            attmaps.Add(18053, "minimum");
            attmaps.Add(17422, "nominal");
            attmaps.Add(18054, "weight");
            return attmaps;

        }

        private async Task<Product> createProductObject(string url, Product parentProd, Product prod, List<RelatedProduct> relatedproducts, List<CrossSellProduct> crosssellprods, Dictionary<string, string> vals, string name, string sdesc, string size, string distribPartNum,string sku,string upc, string unitlabel, double quantity, decimal price, decimal cost, decimal weight, decimal height, decimal width, decimal length)
        {
            Product product = new Product();
     
            product.Weight = (weight * (decimal)quantity) * 454 / 1000;
            product.Height = height / 100;
            product.Width = width / 100 * (decimal)quantity;
            product.Length = length / 100;

            product.Price = price;
            product.ProductCost = cost;
            product.Name = name;
            product.ShortDescription = sdesc;
            product.PackageQuantity = (int)quantity;
            product.FullDescription = prod.FullDescription;
            product.ProductType = ProductType.SimpleProduct;
            product.DistributorPartNumber = distribPartNum;

            product.DistributorPageUrl = url;
            product.Sku = sku;
            product.UPC =upc;


            product.PriceUnitLabel = unitlabel;
            product.CreatedOnUtc = DateTime.UtcNow;
            product.UpdatedOnUtc = DateTime.UtcNow;
            product.AllowCustomerReviews = true;
            product.IsShipEnabled = true;
            product.Published = true;
            product.VisibleIndividually = false;
            product.ViewableIndividually = true;
            product.OrderMinimumQuantity = prod.OrderMinimumQuantity;
            product.OrderMaximumQuantity = 10000;// prod.OrderMaximumQuantity;
            product.ParentGroupedProductId = parentProd.Id;
            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            await _productService.InsertProductAsync(product);
            var originalNewPictureIdentifiers = new Dictionary<int, int>();

            foreach (var productPicture in await _productService.GetProductPicturesByProductIdAsync(prod.Id))
            {
                await _productService.InsertProductPictureAsync(new ProductPicture
                {
                    ProductId = product.Id,
                    PictureId = productPicture.PictureId,
                    DisplayOrder = productPicture.DisplayOrder
                });
                originalNewPictureIdentifiers.Add(productPicture.PictureId, productPicture.Id);
            }

            foreach (var productCategory in await _categoryService.GetProductCategoriesByProductIdAsync(prod.Id, showHidden: true))
            {
                var productCategoryCopy = new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = productCategory.CategoryId,
                    IsFeaturedProduct = productCategory.IsFeaturedProduct,
                    DisplayOrder = productCategory.DisplayOrder
                };

                await _categoryService.InsertProductCategoryAsync(productCategoryCopy);
            }
            foreach (var productManufacturers in await _manufacturerService.GetProductManufacturersByProductIdAsync(prod.Id, true))
            {
                var productManufacturerCopy = new ProductManufacturer
                {
                    ProductId = product.Id,
                    ManufacturerId = productManufacturers.ManufacturerId,
                    IsFeaturedProduct = productManufacturers.IsFeaturedProduct,
                    DisplayOrder = productManufacturers.DisplayOrder
                };

                await _manufacturerService.InsertProductManufacturerAsync(productManufacturerCopy);
            }



            var attributeMapings = getAttributesMappings();
            foreach (var att in await _specificationAttributeService.GetProductSpecificationAttributesAsync(prod.Id))
            {

                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                // newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                //  newCat.AttributeTypeId = att.AttributeTypeId;

                //  newCat.CustomValue = att.CustomValue;

                if (attributeMapings.ContainsKey(att.Id) && vals.ContainsKey(attributeMapings[att.Id]))
                {
                    string attValue = vals[attributeMapings[att.Id]];

                    var SpecificationAttributeId = att.SpecificationAttributeOptionId;
                    newCat.AttributeTypeId = 0;

                    var options = await _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(SpecificationAttributeId);
                    var option = options.Where(o => o.Name.ToLower() == attValue).FirstOrDefault();
                    if (option != null && option.Id != 0)
                    {
                        newCat.SpecificationAttributeOptionId = option.Id;
                    }
                    else
                    {
                        SpecificationAttributeOption neewoption = new SpecificationAttributeOption();
                        neewoption.Name = attValue;// sizef;
                        neewoption.SpecificationAttributeId = SpecificationAttributeId;
                        await _specificationAttributeService.InsertSpecificationAttributeOptionAsync(neewoption);
                        if (neewoption.Id != 0)
                        {
                            newCat.SpecificationAttributeOptionId = neewoption.Id;
                            //  _specificationAttributeService.UpdateProductSpecificationAttribute(newCat);
                        }

                    }

                }
                else
                {
                    newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                    newCat.AttributeTypeId = att.AttributeTypeId;
                    newCat.CustomValue = att.CustomValue;


                }
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                // newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                await _specificationAttributeService.InsertProductSpecificationAttributeAsync(newCat);
            }




            foreach (var relatedProduct in await _productService.GetRelatedProductsByProductId1Async(prod.Id, true))
                await _productService.InsertRelatedProductAsync(
                    new RelatedProduct
                    {
                        ProductId1 = product.Id,
                        ProductId2 = relatedProduct.ProductId2,
                        DisplayOrder = relatedProduct.DisplayOrder
                    });

            foreach (var csProduct in await _productService.GetCrossSellProductsByProductId1Async(prod.Id, true))
                await _productService.InsertCrossSellProductAsync(
                    new CrossSellProduct
                    {
                        ProductId1 = product.Id,
                        ProductId2 = csProduct.ProductId2
                    });
            /*
                 foreach (var prodatt in prod.ProductAttributeMappings)
                 {
                     var prodat = new ProductAttributeMapping();
                     prodat.ProductAttributeId = prodatt.ProductAttributeId;
                     prodat.AttributeControlTypeId = prodatt.AttributeControlTypeId;
                     prodat.IsRequired = prodatt.IsRequired;
                     prodat.ProductId = product.Id;
                     prodat.TextPrompt = prodatt.TextPrompt;
                     foreach (var atval in prodatt.ProductAttributeValues)
                     {
                         var prodval = new ProductAttributeValue();
                         prodval.AssociatedProductId = atval.AssociatedProductId;
                         prodval.AttributeValueTypeId = atval.AttributeValueTypeId;
                         prodval.Quantity = atval.Quantity;
                         prodval.DisplayOrder = atval.DisplayOrder;
                         prodval.IsPreSelected = atval.IsPreSelected;
                         prodval.Name = string.Format(atval.Name, size);
                         //prodval.ProductAttributeMappingId = parentProduct.ProductAttributeMappings.ToList()[0].Id;
                         prodat.ProductAttributeValues.Add(prodval);
                     }
                     _productAttributeService.InsertProductAttributeMapping(prodat);


                 }*/
            //_productService.UpdateProduct(product);
           await _productService.UpdateHasDiscountsAppliedAsync(product);
            await _urlRecordService.SaveSlugAsync(product, await _urlRecordService.ValidateSeNameAsync(product, string.Empty, product.Name, true), 0);
             return product;

        }
        public async Task<Product> createProduct(string url, Product parentProd, Product prod, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, string smalllabel, string biglabel, string unitlabel, string unitLabel, string appender, string sizer, string bigSizer)
        {
            var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n", "").Trim();
            var attss = node.QuerySelectorAll("div#spectable td");
            Product product = new Product();
            
            string name = desc;
            var sizeIndex = name.ToLower().IndexOf(smallSize.FirstOrDefault());

            if (sizeIndex > -1)
            {
                sizer = smalllabel;
                bigSizer = biglabel;
                unitLabel = unitlabel;
                appender = smallSize.FirstOrDefault();
            }
             //name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "");
            name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "").Replace(" 12ft-6in", "").Replace(" x ", " ");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            var odstr = "6.2mm";// name.ToLower().Substring(name.IndexOf(" x ") + 3);
            //odstr = odstr.Substring(0, odstr.IndexOf("\"") + 1);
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
            //if (name.ToLower().IndexOf(" x ") > -1)
            {
                sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
                //sDecs = name.Substring(name.ToLower().IndexOf(" x ") + 9);
            }
            else
            {
                sDecs = name.Substring(name.IndexOf(" ") + 1);

            }
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

            product.Name = newname;
            product.ShortDescription = bigSizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " Quality... " + sizef.ToUpper() + " inner diameter " + sDecs;

                //string sDecs = name.Substring(name.IndexOf(Convert.ToChar(34)) + 2);
             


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
            product.OrderMaximumQuantity = 10000;// prod.OrderMaximumQuantity;
            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            await _productService.InsertProductAsync(product);
            var originalNewPictureIdentifiers = new Dictionary<int, int>();

            foreach (var productPicture in await _productService.GetProductPicturesByProductIdAsync(prod.Id))
            {
                await _productService.InsertProductPictureAsync(new ProductPicture
                {
                    ProductId = product.Id,
                    PictureId = productPicture.PictureId,
                    DisplayOrder = productPicture.DisplayOrder
                });
                originalNewPictureIdentifiers.Add(productPicture.PictureId, productPicture.Id);
            }
         
            foreach (var productCategory in await _categoryService.GetProductCategoriesByProductIdAsync(prod.Id, showHidden: true))
            {
                var productCategoryCopy = new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = productCategory.CategoryId,
                    IsFeaturedProduct = productCategory.IsFeaturedProduct,
                    DisplayOrder = productCategory.DisplayOrder
                };

                await _categoryService.InsertProductCategoryAsync(productCategoryCopy);
            }
            foreach (var productManufacturers in await _manufacturerService.GetProductManufacturersByProductIdAsync(prod.Id, true))
            {
                var productManufacturerCopy = new ProductManufacturer
                {
                    ProductId = product.Id,
                    ManufacturerId = productManufacturers.ManufacturerId,
                    IsFeaturedProduct = productManufacturers.IsFeaturedProduct,
                    DisplayOrder = productManufacturers.DisplayOrder
                };

                await _manufacturerService.InsertProductManufacturerAsync(productManufacturerCopy);
            }

            foreach (var att in await _specificationAttributeService.GetProductSpecificationAttributesAsync(prod.Id))
            {

                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                // newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                //  newCat.AttributeTypeId = att.AttributeTypeId;

                //  newCat.CustomValue = att.CustomValue;

                if (att.Id == 7239)
                {
                 
                    var SpecificationAttributeId = att.SpecificationAttributeOptionId;
                    newCat.AttributeTypeId = 0;

                    var options = await _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(SpecificationAttributeId);
                    var option = options.Where(o => o.Name.ToLower() == sizef).FirstOrDefault();
                    if (option != null && option.Id != 0)
                    {
                        newCat.SpecificationAttributeOptionId = option.Id;
                    }
                    else
                    {
                        SpecificationAttributeOption neewoption = new SpecificationAttributeOption();
                        neewoption.Name = sizef;// sizef;
                        neewoption.SpecificationAttributeId = SpecificationAttributeId;
                        await _specificationAttributeService.InsertSpecificationAttributeOptionAsync(neewoption);
                        if (neewoption.Id != 0)
                        {
                            newCat.SpecificationAttributeOptionId = neewoption.Id;
                            //  _specificationAttributeService.UpdateProductSpecificationAttribute(newCat);
                        }

                    }

                }
                else
                {
                    newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                    newCat.AttributeTypeId = att.AttributeTypeId;
                    newCat.CustomValue = att.CustomValue;


                }
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                // newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                await _specificationAttributeService.InsertProductSpecificationAttributeAsync(newCat);
            }

     

            //_productService.UpdateProduct(product);
            await _productService.UpdateHasDiscountsAppliedAsync(product);
            await _urlRecordService.SaveSlugAsync(product, await _urlRecordService.ValidateSeNameAsync(product, string.Empty, product.Name, true), 0);
           // string seName = product.ValidateSeName("", product.Name, true);
           // _urlRecordService.SaveSlugAsync(product, seName, 0);
//
            return product;
        }
        private Dictionary<int, labelHolder> CreateLabels()
        {
            Dictionary<int, labelHolder> labels = new Dictionary<int, labelHolder>();
            labels.Add(1, new labelHolder()
            {
                shortDescriptionUnitLabel = "Each",
                smallNameUnitLabel = "",
                unitLabel = "each",
                skuAppender = ""
            });
            labels.Add(5, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} pack",
                smallNameUnitLabel = "X {0}",
                unitLabel = "per pack of {0}",
                skuAppender = "X{0}"

            });
            labels.Add(10, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} pack",
                smallNameUnitLabel = "X {0}",
                unitLabel = "per pack of {0}",
                skuAppender = "X{0}"

            });
            labels.Add(12, new labelHolder()
            {
                shortDescriptionUnitLabel = "12 feet 6 inches",
                smallNameUnitLabel = "X 12.5'",
                unitLabel = "per 12.5 inches lenght",
                skuAppender = "X12.5"
            });
            labels.Add(20, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"

            });
            labels.Add(25, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"

            });
            labels.Add(50, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            });
            labels.Add(100, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            });
            labels.Add(150, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            });
            labels.Add(200, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            }); 
            labels.Add(250, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet bulk",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet bulk",
                skuAppender = "X{0}"
            });
            labels.Add(300, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            });
            labels.Add(500, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet reel",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet reel",
                skuAppender = "X{0}"
            });

            labels.Add(600, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet bulk",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet bulk",
                skuAppender = "X{0}"
            });
            labels.Add(700, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            });
            labels.Add(900, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet bulk",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet bulk",
                skuAppender = "X{0}"
            });
            labels.Add(1000, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet lenght",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet lenght",
                skuAppender = "X{0}"
            });
            labels.Add(1200, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet bulk",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet bulk",
                skuAppender = "X{0}"
            });
            labels.Add(2000, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet bulk",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet bulk",
                skuAppender = "X{0}"
            });
            labels.Add(3200, new labelHolder()
            {
                shortDescriptionUnitLabel = "{0} feet bulk",
                smallNameUnitLabel = "X {0}'",
                unitLabel = "per {0} feet bulk",
                skuAppender = "X{0}"
            });
            return labels;
        }
        private List<priceholder> getPricesList(HtmlNode priceBoxNode)
        {

            List<priceholder> prices = new List<priceholder>();
            int cnt = 0;
            var txtx = priceBoxNode.ChildNodes.Where(n => n.Name.Equals("#text")).Select(n => n).Skip(2).Take(priceBoxNode.ChildNodes.Where(n => n.Name.Equals("#text")).Select(n => n).ToList().Count() - 5).ToList();
            var spns = priceBoxNode.ChildNodes.Where(n => n.Name.Equals("span")).Select(n => n).Take(2).ToList();
            string pricestr = spns[0].InnerText;
            pricestr = pricestr.Substring(pricestr.IndexOf("$") + 1);
            pricestr = pricestr.Substring(0, (pricestr.IndexOf("&nbsp")));
            string coststr = spns[1].InnerText;
            coststr = coststr.Substring(coststr.IndexOf("$") + 1);
            coststr = coststr.Substring(0, (coststr.IndexOf("&nbsp")));
            if (Regex.Match(spns[0].InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Success && Regex.Match(spns[1].InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Success)
            {
                priceholder prochold = new priceholder();
                prochold.cost = Regex.Match(spns[1].InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value;
                prochold.unitcost = Decimal.Parse(prochold.cost.Replace("$", ""));
                prochold.quantity = 1;
                prochold.totalcost = prochold.quantity * prochold.unitcost;
                prochold.unitprice = Decimal.Parse(Regex.Match(spns[0].InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value.Replace("$", ""));
                prochold.totalprice = prochold.quantity * prochold.unitprice;
                //temp fix for wrong quantity of 8 instead of 100
                if (prochold.quantity != 8)
                    prices.Add(prochold);
                // prices.Add(prochold);
                cnt++;

            }
            //   var textnodes = priceBoxNode.ChildNodes[4].ChildNodes.Where(n => n.Name.Equals("#text")).Select(n => n).ToList();
            foreach (var nod in txtx)
            {
                if (Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft"), @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Success && Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft").Substring(Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft"), @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d\d)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Success)
                {
                    priceholder prochold = new priceholder();
                    prochold.cost = Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft"), @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value;
                    prochold.unitcost = Decimal.Parse(prochold.cost.Replace("$", ""));
                    prochold.quantity = Int32.Parse(Regex.Match(nod.InnerText.Substring(Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft"), @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Value);
                    prochold.totalcost = prochold.quantity * prochold.unitcost;
                    prochold.unitprice = (decimal)(((double)prochold.unitcost * 1.25));
                    prochold.totalprice = (decimal)(((double)prochold.totalcost * 1.25));
                    //temp fix for wrong quantity of 8 instead of 100
                    if (prochold.quantity != 8)
                        prices.Add(prochold);
                    // prices.Add(prochold);
                    cnt++;

                }

            }

            /*
            string pricestr = priceBoxNode.ChildNodes[1].InnerText;
            pricestr = pricestr.Substring(pricestr.IndexOf("$") + 1);
            pricestr = pricestr.Substring(0, (pricestr.IndexOf("&nbsp")));
            string coststr = string.Empty;
            List<priceholder> prices = new List<priceholder>();
            int cnt = 0;
            if (priceBoxNode.ChildNodes[4].ChildNodes.Count > 2)
            {
                var textnodes = priceBoxNode.ChildNodes[4].ChildNodes.Where(n => n.Name.Equals("#text")).Select(n => n).ToList();
                foreach (var nod in textnodes)
                {
                    if (Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Success && Regex.Match(nod.InnerText.Substring(Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d\d)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Success)
                    {
                        priceholder prochold = new priceholder();
                        prochold.cost = Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value;
                        prochold.unitcost = Decimal.Parse(prochold.cost.Replace("$", ""));
                        prochold.quantity = Int32.Parse(Regex.Match(nod.InnerText.Substring(Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Value);
                        prochold.totalcost = prochold.quantity * prochold.unitcost;
                        prochold.unitprice = (decimal)(((double)prochold.unitcost * 1.25));
                        prochold.totalprice = (decimal)(((double)prochold.totalcost * 1.25));
                        //temp fix for wrong quantity of 8 instead of 100
                        if (prochold.quantity != 8)
                            prices.Add(prochold);
                        // prices.Add(prochold);
                        cnt++;

                    }

                }
            }
            else
            {
                coststr = priceBoxNode.ChildNodes[4].ChildNodes[1].InnerText;
                coststr = coststr.Substring(coststr.IndexOf("$") + 1);
                coststr = coststr.Substring(0, (coststr.IndexOf("&nbsp")));
                priceholder prochold = new priceholder();
                prochold.cost = coststr;//.Substring(0, (coststr.IndexOf("&nbsp")));
                prochold.unitcost = Decimal.Parse(prochold.cost.Replace("$", ""));
                prochold.quantity = 1;
                prochold.totalcost = prochold.quantity * prochold.unitcost;
                Decimal pricve = 0;
                if (Decimal.TryParse(pricestr, out pricve))
                {
                    prochold.unitprice = pricve;
                    prochold.totalprice = pricve;

                }
                else
                {
                    prochold.unitprice = (decimal)(((double)prochold.unitcost * 1.25));
                    prochold.totalprice = (decimal)(((double)prochold.totalcost * 1.25));

                }

                prices.Add(prochold);
            }*/
            /* if (priceBoxNode.ChildNodes[4].ChildNodes.Count > 2)
             {
                 var textnodes = priceBoxNode.ChildNodes[4].ChildNodes.Where(n => n.Name.Equals("#text")).Select(n => n).ToList();
                 foreach (var nod in textnodes)
                 {
                     if (Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Success && Regex.Match(nod.InnerText.Substring(Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d\d)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Success)
                     {
                         priceholder prochold = new priceholder();
                         prochold.cost = Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value;
                         prochold.unitcost = Decimal.Parse(prochold.cost.Replace("$", ""));
                         prochold.quantity = Int32.Parse(Regex.Match(nod.InnerText.Substring(Regex.Match(nod.InnerText, @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Value);
                         prochold.totalcost = prochold.quantity * prochold.unitcost;
                         prochold.unitprice = (decimal)(((double)prochold.unitcost * 1.25));
                         prochold.totalprice = (decimal)(((double)prochold.totalcost * 1.25));
                         //temp fix for wrong quantity of 8 instead of 100
                         if (prochold.quantity != 8)
                             prices.Add(prochold);
                         // prices.Add(prochold);
                         cnt++;

                     }

                 }
             }
             else
             {
                 coststr = priceBoxNode.ChildNodes[4].ChildNodes[1].InnerText;
                 coststr = coststr.Substring(coststr.IndexOf("$") + 1);
                 coststr = coststr.Substring(0, (coststr.IndexOf("&nbsp")));
                 priceholder prochold = new priceholder();
                 prochold.cost = coststr;//.Substring(0, (coststr.IndexOf("&nbsp")));
                 prochold.unitcost = Decimal.Parse(prochold.cost.Replace("$", ""));
                 prochold.quantity = 1;
                 prochold.totalcost = prochold.quantity * prochold.unitcost;
                 Decimal pricve = 0;
                 if (Decimal.TryParse(pricestr, out pricve))
                 {
                     prochold.unitprice = pricve;
                     prochold.totalprice = pricve;

                 }
                 else
                 {
                     prochold.unitprice = (decimal)(((double)prochold.unitcost * 1.25));
                     prochold.totalprice = (decimal)(((double)prochold.totalcost * 1.25));

                 }

                 prices.Add(prochold);
             }*/
            return prices;
        }
        private string getFullDescriptionFromNode(HtmlNode node)
        {
            //old page html.
            //var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n", "").Trim();
            var desc = node.QuerySelector("div#pageDescription").QuerySelector("h3").InnerHtml.ToString().Trim();
            return desc;
        }
        public async Task<Product> createSingleProduct(string url, Product parentProd, Product prod, List<RelatedProduct> relatedproducts, List<CrossSellProduct> crosssellprods, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, Dictionary<int, labelHolder> labels, string smalllabel, string biglabel, string unitlabel, string unitLabel, string appender, string sizer, string bigSizer, string height, string width, string length)
        {
            //string url; 
            string name = string.Empty;
            string sdesc = string.Empty;
            string innerDiameter = string.Empty;
            string distribPartNum = string.Empty;
            string sku = string.Empty;
            string upc = string.Empty;
            //string unitlabel = string.Empty;
            double quantity = 0;
            decimal price = 0;
            decimal cost = 0;
            Product product = new Product();
            Product mainProduct = new Product();


            HtmlNode priceBoxNode = node.QuerySelector("div.price-box");
            var priceList = getPricesList(priceBoxNode);
            decimal heighti = 0;
            decimal widthi = 0;
            decimal lengthi = 0;
            decimal.TryParse(height, out heighti);
            decimal.TryParse(width, out widthi);
            decimal.TryParse(length, out lengthi);


            var tdesc = getFullDescriptionFromNode(node);
            var vals = getAttributeValues(node);
            if (vals.ContainsKey("pipe"))
            {
                innerDiameter = vals["pipe"];

            }
            string tname = tdesc;
            var sizeIndex = tname.ToLower().IndexOf(smallSize.FirstOrDefault());

            if (sizeIndex > -1)
            {
                sizer = smalllabel;
                bigSizer = biglabel;
                unitLabel = unitlabel;
                appender = smallSize.FirstOrDefault();
            }

            // var sizeIndex = tname.ToLower().IndexOf(smallSize.FirstOrDefault());

            // if (sizeIndex > -1)
            //  {
            // sizer = smalllabel;
            // bigSizer = biglabel;
            // unitLabel = unitlabelt;
            //  appender = smallSize.FirstOrDefault();
            //   }
            //name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "");
            tname = tname.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "").Replace(" 12ft-6in", "").Replace(" x ", " ");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            var odstr = "6.2mm";// name.ToLower().Substring(name.IndexOf(" x ") + 3);
            //odstr = odstr.Substring(0, odstr.IndexOf("\"") + 1);
            // string sizef = string.Empty;
            if (vals.ContainsKey("hose"))
            {
                innerDiameter = vals["hose"];

            }
            string tDecs;
            if (tname.IndexOf(Convert.ToChar(34)) > -1)
            //if (name.ToLower().IndexOf(" x ") > -1)
            {
                tDecs = tname.Substring(tname.IndexOf(Convert.ToChar(34)) + 2);
                //sDecs = name.Substring(name.ToLower().IndexOf(" x ") + 9);
            }
            else
            {
                tDecs = tname.Substring(tname.IndexOf(" ") + 1);
            }
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;

            

            string shortProdCode = tname.Substring(0, tname.IndexOf("-")).ToUpper();
            
            int partnumber = 0;
            var partNods = node.QuerySelectorAll("div.product-form input").Where(c => c.Attributes["name"] != null).ToDictionary(x => x.Attributes["name"].Value.ToLower(), x => x);
            if (partNods.ContainsKey("addpnum0"))
            {
                distribPartNum = partNods["addpnum0"].Attributes["value"].Value.Trim();
            }
            sku = node.QuerySelector("div#product h1").InnerText.ToUpper();
            string skutext = node.QuerySelectorAll("div.description-box p")[1].InnerText;
            upc = skutext.Substring(skutext.IndexOf(";") + 1).ToUpper();

            priceList = priceList.OrderBy(p => p.quantity).ToList();
           
            name = string.Format("{0} {1} {2} ", innerDiameter, sizer, shortProdCode) +  myTI.ToTitleCase(tDecs);
            // TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
            // string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

            // product.Name = newname;
            sdesc = string.Format("{0} - {1} Quality... {2} inner diameter ", bigSizer, shortProdCode, innerDiameter) + tDecs.ToLower();

            decimal weight = 0;
           // decimal.TryParse(vals["weight"], out weight);

            var priceo = priceList.Where(p => p.quantity == 1).FirstOrDefault();
            if (priceo != null && priceo.quantity == 1)
            {
                mainProduct = await createProductObject(url, parentProd, prod, relatedproducts, crosssellprods,vals, name, sdesc, innerDiameter, distribPartNum, sku + appender, upc, unitLabel, priceo.quantity, priceo.totalprice, priceo.totalcost, weight, heighti,widthi,lengthi);

            }


            
            bool hasTierprices = false;

            for (int i = 0; i < priceList.Count(); i++)
            {
                if (priceList[i].quantity != 1)
                {
                    TierPrice tierPrice = new TierPrice();
                    tierPrice.Price = priceList[i].unitprice;
                    tierPrice.Quantity = priceList[i].quantity;
                    tierPrice.ProductId = mainProduct.Id;
                   await _productService.InsertTierPriceAsync(tierPrice);
                    hasTierprices = true;
                }

            }
            if (hasTierprices)
            {
                mainProduct.HasTierPrices = true;
               await _productService.UpdateProductAsync(mainProduct);
            }
            return mainProduct;
        }

        public async Task<Product> createMultiProducts(string url, Product parentProd, Product prod,List<RelatedProduct> relatedproducts, List<CrossSellProduct> crosssellprods, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, Dictionary<int, labelHolder> labels, string height, string width, string length)
        {
                       //string url; 
            string name = string.Empty; 
                string sdesc = string.Empty; 
                string innerDiameter = string.Empty; 
                string distribPartNum = string.Empty;
                string sku = string.Empty;
                string upc = string.Empty; 
                string unitlabel = string.Empty; 
                double quantity = 0;
                decimal price = 0;
                decimal cost = 0;
                Product product = new Product();
            Product mainProduct = new Product();


            HtmlNode priceBoxNode = node.QuerySelector("div.price-box");
            var priceList = getPricesList(priceBoxNode);
            
            
            var tdesc = getFullDescriptionFromNode(node);

            var vals = getAttributeValues(node);
            string reducesize = string.Empty;
            string hoselenght = string.Empty;
            if (vals.ContainsKey("minimum"))
            {
                innerDiameter = vals["minimum"];

            }
             if (vals.ContainsKey("pipe"))
            {
                reducesize = vals["pipe"];

            }
            if (vals.ContainsKey("assembly1"))
            {
                hoselenght = vals["assembly1"];

            }
           // if (string.IsNullOrEmpty(innerDiameter))
            //    innerDiameter = "1/2\"";
            decimal heighti = 0;
            decimal widthi = 0;
            decimal lengthi = 0;
            decimal.TryParse(height, out heighti);
            decimal.TryParse(width, out widthi);
            decimal.TryParse(length, out lengthi);

            string tname = tdesc;
            // var sizeIndex = tname.ToLower().IndexOf(smallSize.FirstOrDefault());

            // if (sizeIndex > -1)
            //  {
            // sizer = smalllabel;
            // bigSizer = biglabel;
            // unitLabel = unitlabelt;
            //  appender = smallSize.FirstOrDefault();
            //   }
            //name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "");
            tname = tname.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "").Replace(" 12ft-6in", "");//.Replace(" x ", " ").Replace(" 20ft ", " ");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            var odstr = "6.2mm";// name.ToLower().Substring(name.IndexOf(" x ") + 3);
            //odstr = odstr.Substring(0, odstr.IndexOf("\"") + 1);
            // string sizef = string.Empty;
               string tDecs;
           // if (tname.IndexOf(Convert.ToChar(34)) > -1)
           if (tname.ToLower().IndexOf("ft ") > -1)
            {
                 tDecs = tname.Substring(tname.IndexOf(Convert.ToChar(34)) + 2);
               // tDecs = tname.Substring(tname.ToLower().IndexOf("ft ") + 3);
            }
            else
            {
                tDecs = tname.Substring(tname.IndexOf(" ") + 1);
            }
            //string shortProdCode = tname.Substring(0, tname.IndexOf("-")).ToUpper();
            string shortProdCode = node.QuerySelector("h1").InnerText.Substring(0, node.QuerySelector("h1").InnerText.IndexOf("-")).ToUpper();
             innerDiameter = node.QuerySelector("h1").InnerText.ToUpper();
            innerDiameter = innerDiameter.Substring(innerDiameter.IndexOf("-") + 1, innerDiameter.Length - (innerDiameter.IndexOf("-") + 1));
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo;

            int partnumber = 0;
            var partNods = node.QuerySelectorAll("div.product-form input").Where(c => c.Attributes["name"] != null).ToDictionary(x => x.Attributes["name"].Value.ToLower(), x => x);
            if (partNods.ContainsKey("addpnum0"))
            {
                distribPartNum = partNods["addpnum0"].Attributes["value"].Value.Trim();
            }
            sku = node.QuerySelector("div#content h1").InnerText.ToUpper();
            string skutext = node.QuerySelectorAll("div.description-box p")[1].InnerText;
            upc = skutext.Substring(skutext.IndexOf(";") + 1).ToUpper();
            decimal weight = 0;
            decimal.TryParse(vals["weight"].Replace(" lb","").Trim(), out weight);
            weight = weight * 454 / 1000;
            priceList = priceList.OrderBy(p => p.quantity).ToList();
           Double diameternumber = new FractionalNumber(innerDiameter.Replace("-", " ").Replace("in", "").Replace("\"", "").Trim());
            //Double pipeaixenumber = new FractionalNumber(reducesize.Replace("-", " ").Replace("in", "").Replace("\"", "").Trim());
            //widthi = ((diameternumber > pipeaixenumber) ? (decimal)(diameternumber * 1.06) : (decimal)(pipeaixenumber * 1.06)) * (decimal)2.54;
            heighti = (((decimal)(diameternumber * 1.3)) * (decimal)2.54) + (decimal)0.8;
          // heighti = ((decimal)(diameternumber * 1.03)) * (decimal)2.54;
           lengthi =( (decimal)(diameternumber * 1.3)) * (decimal)2.54;
            // heighti = ( (diameternumber > pipeaixenumber) ? (decimal)(diameternumber * 1.06) : (decimal)(pipeaixenumber * 1.06)) * (decimal)2.54;
            tDecs = tDecs.Replace(" - ", " mm - ");
            for (int i = 0; i < priceList.Count();i ++)
            {

                //name = string.Format("{0} {1} ", string.Format(labels[priceList[i].quantity].smallNameUnitLabel, priceList[i].quantity), shortProdCode) + myTI.ToTitleCase(tDecs).Replace(" Mm ", " mm ");
                name = string.Format("{0}-{1} ", shortProdCode, innerDiameter) + myTI.ToTitleCase(tDecs).Replace(" Mm ", " mm ");

                // name = string.Format("{0} {1} {2} ", innerDiameter, string.Format(labels[priceList[i].quantity].smallNameUnitLabel, priceList[i].quantity), shortProdCode) + myTI.ToTitleCase(tDecs);
                //name = string.Format("{0} X {3} {1} {2} ", innerDiameter, string.Format(labels[priceList[i].quantity].smallNameUnitLabel, priceList[i].quantity), shortProdCode, reducesize) + myTI.ToTitleCase(tDecs);// + " Elbow";
                // TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
                // string newname = sizef + sizer + name.Substring(0, name.IndexOf("-")).ToUpper() + " " + myTI.ToTitleCase(sDecs);

                // product.Name = newname;
                sdesc = string.Format("{0} - {1} Quality... ", string.Format(labels[priceList[i].quantity].shortDescriptionUnitLabel, priceList[i].quantity), shortProdCode) + tDecs.ToLower();
                //sdesc = string.Format("{0} - {1} Quality... {2} hose size {3} pipe size ", string.Format(labels[priceList[i].quantity].shortDescriptionUnitLabel, priceList[i].quantity), shortProdCode, innerDiameter, reducesize) + tDecs.ToLower();// +" elbow";
                //sdesc = string.Format("{0} long - {1} Quality... {2} inner diameter ", hoselenght, shortProdCode, innerDiameter) + tDecs.ToLower();


                if (i == 0)
                {
                    mainProduct = await createProductObject(url, parentProd, prod, relatedproducts, crosssellprods, vals, name, sdesc, innerDiameter, distribPartNum, sku + string.Format(labels[priceList[i].quantity].skuAppender, priceList[i].quantity), upc, string.Format(labels[priceList[i].quantity].unitLabel, priceList[i].quantity), priceList[i].quantity, priceList[i].totalprice, priceList[i].totalcost, weight, heighti, widthi, lengthi);
                }
                else
                {
                    var tprod = await createProductObject(url, parentProd, prod, relatedproducts, crosssellprods, vals, name, sdesc, innerDiameter, distribPartNum, sku + string.Format(labels[priceList[i].quantity].skuAppender, priceList[i].quantity), upc, string.Format(labels[priceList[i].quantity].unitLabel, priceList[i].quantity), priceList[i].quantity, priceList[i].totalprice, priceList[i].totalcost, weight, heighti, widthi, lengthi);
                }
              

            }
            bool hasTierprices = false;

            for (int i = 0; i < priceList.Count(); i++)
            {
                if (priceList[i].quantity != 1)
                {
                    TierPrice tierPrice = new TierPrice();
                    tierPrice.Price = priceList[i].unitprice;
                    tierPrice.Quantity = priceList[i].quantity;
                    tierPrice.ProductId = mainProduct.Id;
                   await _productService.InsertTierPriceAsync(tierPrice);
                    hasTierprices = true;
                }

            }
            if (hasTierprices)
            {
                mainProduct.HasTierPrices = true;
                await _productService.UpdateProductAsync(mainProduct);
            }
            return mainProduct;
        }


        public async Task<Product> createParentProduct2(string key, Product parentProd, Product prod, HtmlNode node, List<string> smallSize, List<string> bigSize)
        {
             Product product = new Product();

            var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n","").Trim();

                 string name = desc;
            var sizeIndex = name.ToLower().IndexOf(smallSize.FirstOrDefault());
            name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            string sizef = string.Empty;
                  sizef = name.Substring(name.IndexOf(" ") + 1, name.IndexOf(Convert.ToChar(34)) - name.IndexOf(" "));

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
            var options = await _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(4);
            await _specificationAttributeService.InsertSpecificationAttributeOptionAsync(new SpecificationAttributeOption() { Name = "mna", SpecificationAttributeId = 4 });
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

            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;
            product.ParentGroupedProductId = parentProd.Id;

           await _productService.InsertProductAsync(product);

            var originalNewPictureIdentifiers = new Dictionary<int, int>();

            foreach (var productPicture in await _productService.GetProductPicturesByProductIdAsync(prod.Id))
            {
                await _productService.InsertProductPictureAsync(new ProductPicture
                {
                    ProductId = product.Id,
                    PictureId = productPicture.PictureId,
                    DisplayOrder = productPicture.DisplayOrder
                });
                originalNewPictureIdentifiers.Add(productPicture.PictureId, productPicture.Id);
            }

            foreach (var productCategory in await _categoryService.GetProductCategoriesByProductIdAsync(prod.Id, showHidden: true))
            {
                var productCategoryCopy = new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = productCategory.CategoryId,
                    IsFeaturedProduct = productCategory.IsFeaturedProduct,
                    DisplayOrder = productCategory.DisplayOrder
                };

                await _categoryService.InsertProductCategoryAsync(productCategoryCopy);
            }
            foreach (var productManufacturers in await _manufacturerService.GetProductManufacturersByProductIdAsync(prod.Id, true))
            {
                var productManufacturerCopy = new ProductManufacturer
                {
                    ProductId = product.Id,
                    ManufacturerId = productManufacturers.ManufacturerId,
                    IsFeaturedProduct = productManufacturers.IsFeaturedProduct,
                    DisplayOrder = productManufacturers.DisplayOrder
                };

                await _manufacturerService.InsertProductManufacturerAsync(productManufacturerCopy);
            }

        

            foreach (var att in await _specificationAttributeService.GetProductSpecificationAttributesAsync(prod.Id))

            {
                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                newCat.AttributeTypeId = att.AttributeTypeId;
                newCat.CustomValue = att.CustomValue;
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;
                newCat.ProductId = product.Id;
                await _specificationAttributeService.InsertProductSpecificationAttributeAsync(newCat);
            }

            var newCatAtt = new ProductAttributeMapping();
            newCatAtt.AttributeControlTypeId = 2;
            newCatAtt.IsRequired = true;
            newCatAtt.ProductAttributeId = 1;

            newCatAtt.TextPrompt = "Unit";
            newCatAtt.DisplayOrder = 0;
            newCatAtt.ProductId = product.Id;
            //  await _productAttributeService.InsertProductAttributeValueAsync(prodval);
            //productAttributeValues.Add(prodval);
            await _productAttributeService.InsertProductAttributeMappingAsync(newCatAtt);

            await _productService.UpdateHasDiscountsAppliedAsync(product);
            await _urlRecordService.SaveSlugAsync(product, await _urlRecordService.ValidateSeNameAsync(product, string.Empty, product.Name, true), 0);

            return product;
        }

        public async Task<Product> createProduct2(string url, Product parentProd, Product prod, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, string smalllabel, string biglabel, string unitlabel, string unitLabel, string appender, string sizer, string bigSizer)
        {
            var desc = node.QuerySelector("p.description").InnerHtml.ToString().Replace("<span>Part Description:</span><br>\r\n", "").Trim();
            var attss = node.QuerySelectorAll("div#spectable td");
            Product product = new Product();
            
            string name = desc;
            if (name.ToLower().IndexOf(smallSize.FirstOrDefault()) > -1)
            {
                sizer = smalllabel;
                bigSizer = biglabel;
                unitLabel = unitlabel;
                appender = smallSize.FirstOrDefault();
            }
            else
            {
                smallSize[0] = "ght50";
                sizer = " X 50' ";
                bigSizer = "50 feet in lenght";
                unitLabel = unitlabel;
                appender = smallSize.FirstOrDefault();

            }
              name = name.ToLower().Replace(smallSize.FirstOrDefault(), "").Replace(" " + bigSize, "").Replace(" x ", " ");
            //var sizeIndex = name.IndexOf(Convert.ToChar(34))
            //string name = node.Attributes["title"].Value;
            string sizef = string.Empty;
                  sizef = name.Substring(name.IndexOf(" ") + 1, name.IndexOf(Convert.ToChar(34)) - name.IndexOf(" "));

            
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
            product.OrderMaximumQuantity = 1000;// prod.OrderMaximumQuantity;

            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            product.ParentGroupedProductId = parentProd.Id;
            await _productService.InsertProductAsync(product);

            var originalNewPictureIdentifiers = new Dictionary<int, int>();

            foreach (var productPicture in await _productService.GetProductPicturesByProductIdAsync(prod.Id))
            {
                await _productService.InsertProductPictureAsync(new ProductPicture
                {
                    ProductId = product.Id,
                    PictureId = productPicture.PictureId,
                    DisplayOrder = productPicture.DisplayOrder
                });
                originalNewPictureIdentifiers.Add(productPicture.PictureId, productPicture.Id);
            }

            foreach (var productCategory in await _categoryService.GetProductCategoriesByProductIdAsync(prod.Id, showHidden: true))
            {
                var productCategoryCopy = new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = productCategory.CategoryId,
                    IsFeaturedProduct = productCategory.IsFeaturedProduct,
                    DisplayOrder = productCategory.DisplayOrder
                };

                await _categoryService.InsertProductCategoryAsync(productCategoryCopy);
            }
            foreach (var productManufacturers in await _manufacturerService.GetProductManufacturersByProductIdAsync(prod.Id, true))
            {
                var productManufacturerCopy = new ProductManufacturer
                {
                    ProductId = product.Id,
                    ManufacturerId = productManufacturers.ManufacturerId,
                    IsFeaturedProduct = productManufacturers.IsFeaturedProduct,
                    DisplayOrder = productManufacturers.DisplayOrder
                };

                await _manufacturerService.InsertProductManufacturerAsync(productManufacturerCopy);
            }
       

            foreach (var att in await _specificationAttributeService.GetProductSpecificationAttributesAsync(prod.Id))

            {
                var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                newCat.AttributeTypeId = att.AttributeTypeId;
                newCat.CustomValue = att.CustomValue;
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                await _specificationAttributeService.InsertProductSpecificationAttributeAsync(newCat);
            }


            //_productService.UpdateProduct(product);
            await _productService.UpdateHasDiscountsAppliedAsync(product);
            await _urlRecordService.SaveSlugAsync(product, await _urlRecordService.ValidateSeNameAsync(product, string.Empty, product.Name, true), 0);

            return product;
        }

        public async Task<Product> makeCopyProduct(string url, Product parentProd, Product prod, HtmlNode node, List<string> smallSize /*x12.5*/, List<string> bigSize/* x 12ft-6in*/, string smalllabel, string biglabel, string unitlabel)
        {
             var attss = node.QuerySelectorAll("div#spectable td");
            Product product = new Product();
           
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
            product.OrderMaximumQuantity = 10000;// prod.OrderMaximumQuantity;

            product.SubjectToAcl = prod.SubjectToAcl;

            product.LimitedToStores = prod.LimitedToStores;
            product.ManageInventoryMethod = ManageInventoryMethod.DontManageStock;

            product.ParentGroupedProductId = parentProd.Id;
            await _productService.InsertProductAsync(product);

            var originalNewPictureIdentifiers = new Dictionary<int, int>();

            foreach (var productPicture in await _productService.GetProductPicturesByProductIdAsync(prod.Id))
            {
                await _productService.InsertProductPictureAsync(new ProductPicture
                {
                    ProductId = product.Id,
                    PictureId = productPicture.PictureId,
                    DisplayOrder = productPicture.DisplayOrder
                });
                originalNewPictureIdentifiers.Add(productPicture.PictureId, productPicture.Id);
            }

            foreach (var productCategory in await _categoryService.GetProductCategoriesByProductIdAsync(prod.Id, showHidden: true))
            {
                var productCategoryCopy = new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = productCategory.CategoryId,
                    IsFeaturedProduct = productCategory.IsFeaturedProduct,
                    DisplayOrder = productCategory.DisplayOrder
                };

                await _categoryService.InsertProductCategoryAsync(productCategoryCopy);
            }
            foreach (var productManufacturers in await _manufacturerService.GetProductManufacturersByProductIdAsync(prod.Id, true))
            {
                var productManufacturerCopy = new ProductManufacturer
                {
                    ProductId = product.Id,
                    ManufacturerId = productManufacturers.ManufacturerId,
                    IsFeaturedProduct = productManufacturers.IsFeaturedProduct,
                    DisplayOrder = productManufacturers.DisplayOrder
                };

                await _manufacturerService.InsertProductManufacturerAsync(productManufacturerCopy);
            }
            
            foreach (var att in await _specificationAttributeService.GetProductSpecificationAttributesAsync(prod.Id))
          
                {
                     var newCat = new ProductSpecificationAttribute();
                newCat.AllowFiltering = att.AllowFiltering;
                newCat.AttributeTypeId = att.AttributeTypeId;
                newCat.CustomValue = att.CustomValue;
                newCat.ShowOnProductPage = att.ShowOnProductPage;
                newCat.SpecificationAttributeOptionId = att.SpecificationAttributeOptionId;
                newCat.DisplayOrder = att.DisplayOrder;

                await _specificationAttributeService.InsertProductSpecificationAttributeAsync(newCat);
            }


            //_productService.UpdateProduct(product);
            await _productService.UpdateHasDiscountsAppliedAsync(product);
            await _urlRecordService.SaveSlugAsync(product, await _urlRecordService.ValidateSeNameAsync(product, string.Empty, product.Name, true), 0);

            return product;
        }
        public async Task addAssociaterProduct(Product associatedProduct, Product parentProduct, string bigLabel)
        {

            
            //var map = parentProduct.ProductAttributeMappings;
            //var mapat = map.ToList()[0].ProductAttributeValues.Count()
            var prodAttributes = await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(parentProduct.Id);
            if (prodAttributes.ToList().Count > 0)
            {
                var productAttributeValues = await _productAttributeService.GetProductAttributeValuesAsync(prodAttributes.ToList()[0].Id);
                var prodval = new ProductAttributeValue();
                prodval.AssociatedProductId = associatedProduct.Id;
                prodval.AttributeValueTypeId = 10;
                prodval.Quantity = 1;
                prodval.DisplayOrder = productAttributeValues.Count();
                prodval.IsPreSelected = productAttributeValues.Count() == 0;
                prodval.Name = productAttributeValues.Count() == 0 ? "per foot" : bigLabel;
                prodval.ProductAttributeMappingId = prodAttributes.ToList()[0].Id;
                await _productAttributeService.InsertProductAttributeValueAsync(prodval);
                productAttributeValues.Add(prodval);
                await _productAttributeService.UpdateProductAttributeMappingAsync(prodAttributes.ToList()[0]);
                //await  _productService.UpdateProductAsync(parentProduct);
            }

           
        }
        public async Task<int> ScrapeProduct(HtmlNode nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
           Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
           Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            //int grandParentId = 394;
            int sampleId = 1150;
            var key = "";
            nodes = nodes.QuerySelector("div#product");
           // var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var parentProduct = await _productService.GetProductByIdAsync(sampleId);
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            //var parentProduct = createParentProduct(key, grandParent, sampleProduct, nodes, smallSize, bigSize);
            var associatedProduct = await createProduct(key, parentProduct, parentProduct, nodes, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
            await addAssociaterProduct(associatedProduct, parentProduct, unitlabel);
            var associatedProduct2 = await createProduct(key, parentProduct, parentProduct, nodes, smallSize, bigSize, smalllabel, biglabel, "per 100 feet coil", "per 100 feet coil", "X100", " X 100' ", " 100 feet coil - ");
            await addAssociaterProduct(associatedProduct2, parentProduct, "per 100 feet coil");
               var associatedProduct3 = await createProduct(key, parentProduct, parentProduct, nodes, smallSize, bigSize, smalllabel, biglabel, "per 1200 feet bulk", "per 1200 feet bulk", "X1200", " X 1200' ", " 1200 feet bulk - ");
            await addAssociaterProduct(associatedProduct3, parentProduct, "per 1200 feet bulk");

            /*
            foreach (var nod in nodes)
            {
                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    if (!parentNodeDic.ContainsKey(nod.InnerText.ToLower().Substring(0, 8)))
                    {
                        var holder = new TempProdHolder();
                        nodes = nod;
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
        

        public async Task<int> ScrapeMultiProducts(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel, string height, string width, string length)
        {
            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
           // int grandParentId = 1692;
           // int sampleId = 1693;
            int grandParentId = 2834;
            int sampleId = 2833;
            var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var sampleProduct = await _productService.GetProductByIdAsync(sampleId);
            // var nod = nodes[0];
            var newnodes = nodes.ToList();
          newnodes = nodes.Take(9).ToList();
            //newnodes.AddRange(nodes.Skip(5).Take(2).ToList());
            ///newnodes.AddRange(nodes.Skip(8).Take(1).ToList());
           // newnodes.AddRange(nodes.Skip(12).Take(5).ToList());
            foreach (var nod in newnodes)
            {


                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    var weby = new HtmlWeb();
                    try
                    {
                        var itemdoc = weby.Load("https://www.greenlinehose.com/" + nod.Attributes["href"].Value);
                        var productNode = itemdoc.DocumentNode.QuerySelector("div#content");
                        if (productNode != null)
                        {
                            var prodTitle = productNode.QuerySelector("h1").InnerText.Replace("&nbsp;", "").Trim();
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
            var labelDictionary = CreateLabels();
            var relprods = await _productService.GetRelatedProductsByProductId1Async(sampleProduct.Id);
            var crossselprods = await _productService.GetCrossSellProductsByProductId1Async(sampleProduct.Id);

            var nodeDicKeysSorted = parentNodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                await ProcessListWithParent(keyo, parentNodeDic[keyo], grandParent, sampleProduct, relprods.ToList(), crossselprods.ToList(), smallSize, bigSize, smalllabel, biglabel, unitlabel, labelDictionary, height, width , length);
            }


            return nodes.Count;
        }
        public async Task<int> ScrapeMultiProductsNoParent(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel, string height, string width, string length)
        {
            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            // int grandParentId = 1692;
            // int sampleId = 1693;
            int grandParentId = 2850;
            int sampleId = 2852;
            var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var sampleProduct = await _productService.GetProductByIdAsync(sampleId);
            // var nod = nodes[0];
            var newnodes = nodes.ToList();
            newnodes = nodes.Take(9).ToList();
           // newnodes = nodes.Skip(10).Take(3).ToList();
            //newnodes.AddRange(nodes.Skip(5).Take(2).ToList());
            ///newnodes.AddRange(nodes.Skip(8).Take(1).ToList());
           // newnodes.AddRange(nodes.Skip(12).Take(5).ToList());
            foreach (var nod in newnodes)
            {


                if (string.IsNullOrEmpty(exception) || !nod.InnerText.ToLower().StartsWith(exception.ToLower()))
                {
                    var weby = new HtmlWeb();
                    try
                    {
                        var itemdoc = weby.Load("https://www.greenlinehose.com/" + nod.Attributes["href"].Value);
                        var productNode = itemdoc.DocumentNode.QuerySelector("div#content");
                        if (productNode != null)
                        {
                            var prodTitle = productNode.QuerySelector("h1").InnerText.Replace("&nbsp;", "").Trim();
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
            var labelDictionary = CreateLabels();
            var relprods = await _productService.GetRelatedProductsByProductId1Async(sampleProduct.Id);
            var crossselprods = await _productService.GetCrossSellProductsByProductId1Async(sampleProduct.Id);

            var nodeDicKeysSorted = parentNodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                await ProcessListNoParent(keyo, parentNodeDic[keyo], grandParent, sampleProduct, relprods.ToList(), crossselprods.ToList(), smallSize, bigSize, smalllabel, biglabel, unitlabel, labelDictionary, height, width, length);
            }


            return nodes.Count;
        }
        /* public int GetTierPrices()
           {
               Dictionary<int, HtmlNode> nodeDic = new Dictionary<int, HtmlNode>();
               Dictionary<int, TempProdHolder> parentNodeDic = new Dictionary<int, TempProdHolder>();
               int grandParentId = 1218;
               int sampleId = 1219;
               var prods = await _productService.SearchProducts();
               var prod2s = prods.Where(p => p.PackageQuantity == 1 && p.DistributorPageUrl != null).ToList();

               // var nod = nodes[0];
               foreach (var nod in prod2s)
               {


                       var weby = new HtmlWeb();
                       try
                       {

                           var itemdoc = weby.Load(nod.DistributorPageUrl);
                           var productNode = itemdoc.DocumentNode.QuerySelector("div#product");
                           if (productNode != null)
                           {
                               TempProdHolder hold = new TempProdHolder();
                               hold.prod = nod;
                               hold.node = productNode;
                               parentNodeDic.Add(nod.Id, hold);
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

               var cnt = parentNodeDic.Count;
                var nodeDicKeysSorted = parentNodeDic.Keys.ToList();
               foreach (var keyo in nodeDicKeysSorted)
               {
                   HtmlNode priceBoxNode = parentNodeDic[keyo].node.QuerySelector("div.price-box");
                   if (priceBoxNode != null)
                   {
                       var priceList = getPricesList(priceBoxNode);
                       priceList = priceList.OrderBy(p => p.quantity).ToList();
                       bool hasTierprices = false;

                       for (int i = 0; i < priceList.Count(); i++)
                       {
                           if (priceList[i].quantity != 1)
                           {
                               TierPrice tierPrice = new TierPrice();
                               tierPrice.Price = priceList[i].unitprice;
                               tierPrice.Quantity = priceList[i].quantity;
                               tierPrice.ProductId = keyo;
                               _productService.InsertTierPrice(tierPrice);
                               hasTierprices = true;
                           }
                       }
                       if (hasTierprices)
                       {
                           parentNodeDic[keyo].prod.HasTierPrices = true;
                           _productService.UpdateProduct(parentNodeDic[keyo].prod);
                       }
                   }

               }


               return 0;
           }
           */
        public async Task<int> ScrapeProducts(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 1171;
            int sampleId = 1173;
            var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var sampleProduct = await _productService.GetProductByIdAsync(sampleId);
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
            var labelDictionary = CreateLabels();

            foreach (var keyo in nodeDicKeysSorted)
            {
                await ProcessList(keyo, parentNodeDic[keyo], grandParent, sampleProduct, smallSize, bigSize, labelDictionary, smalllabel, biglabel, unitlabel);
            }


            return nodes.Count;
        }


        public async Task<int> ScrapeProducts2(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {

            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 1172;
            int sampleId = 1174;
            var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var sampleProduct = await _productService.GetProductByIdAsync(sampleId);
           // nodes = nodes.Skip(3).Take(4).Select(x => x).ToList();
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
                                //newProdTitle = prodTitle.Substring(0, prodTitle.ToLower().IndexOf("x")).Trim();
                            }
                            //prodTitle = prodTitle.Substring(1, prodTitle.IndexOf("&nbsp") - 1);
                            if (!parentNodeDic.ContainsKey("https://www.greenlinehose.com/" + nod.Attributes["href"].Value))
                            {
                                var holder = new TempProdHolder();
                                holder.node = productNode;
                               
                                parentNodeDic.Add("https://www.greenlinehose.com/" + nod.Attributes["href"].Value, holder);
                            }
                            
                            if (prodTitle.ToLower().IndexOf("x") < 0)
                            {
                               // parentNodeDic["https://www.greenlinehose.com/" + nod.Attributes["href"].Value].node = productNode;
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
                await ProcessList2(keyo, parentNodeDic[keyo], grandParent, sampleProduct, smallSize, bigSize, smalllabel, biglabel, unitlabel);
            }


            return nodes.Count;
          
        }
        public async Task<int> ScrapeProducts3(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 942;
            int sampleId = 946;
            var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var sampleProduct = await _productService.GetProductByIdAsync(sampleId);
            nodes = nodes.Skip(3).Take(4).Select(x => x).ToList();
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
                                 newProdTitle = prodTitle.Substring(0, prodTitle.ToLower().IndexOf("ght") + 3).Trim();
                           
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
                                parentNodeDic[newProdTitle].node = productNode;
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
                await ProcessList3(keyo, parentNodeDic[keyo], grandParent, sampleProduct, smallSize, bigSize, smalllabel, biglabel, unitlabel);
            }


            return nodes.Count;
        }
        public async Task<int> ScrapeProducts4(IList<HtmlNode> nodes, string exception, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            Dictionary<string, HtmlNode> nodeDic = new Dictionary<string, HtmlNode>();
            Dictionary<string, TempProdHolder> parentNodeDic = new Dictionary<string, TempProdHolder>();
            int grandParentId = 961;
            int sampleId = 962;
            var grandParent = await _productService.GetProductByIdAsync(grandParentId);
            var sampleProduct = await _productService.GetProductByIdAsync(sampleId);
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
                            //    newProdTitle = prodTitle.Substring(0, prodTitle.ToLower().IndexOf("x")).Trim();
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
                await ProcessList2(keyo, parentNodeDic[keyo], grandParent, sampleProduct, smallSize, bigSize, smalllabel, biglabel, unitlabel);
            }


            return nodes.Count;
        }


        public async Task ProcessListWithParent(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<RelatedProduct> relprods, List<CrossSellProduct> crosssellprods, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel, Dictionary<int, labelHolder> labels, string height, string width, string length)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var parentProduct = await createParentProduct(key, grandParent, sampleProduct, relprods.ToList(), crosssellprods, holder.node, smallSize, bigSize);
            var nodeDicKeysSorted = holder.nodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                var associatedProduct = await createMultiProducts(holder.nodeDic[keyo].url, parentProduct, sampleProduct, relprods.ToList(), crosssellprods, holder.nodeDic[keyo].node, smallSize, bigSize, labels, height, width, length);
                //var associatedProduct = createMultiProducts(holder.nodeDic[keyo].url, grandParent, sampleProduct, relprods.ToList(), crosssellprods, holder.nodeDic[keyo].node, smallSize, bigSize, labels, height, width, length);
                //var associatedProduct = createProduct(holder.nodeDic[keyo].url, parentProduct, sampleProduct, holder.nodeDic[keyo].node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
                await addAssociaterProduct(associatedProduct, parentProduct, unitlabel);
                //addAssociaterProduct(associatedProduct, grandParent, unitlabel);

            }

        }
        public async Task ProcessListNoParent(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<RelatedProduct> relprods, List<CrossSellProduct> crosssellprods, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel, Dictionary<int, labelHolder> labels, string height, string width, string length)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            //var parentProduct = createParentProduct(key, grandParent, sampleProduct, relprods.ToList(), crosssellprods, holder.node, smallSize, bigSize);
            var nodeDicKeysSorted = holder.nodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                //var associatedProduct = createMultiProducts(holder.nodeDic[keyo].url, parentProduct, sampleProduct, relprods.ToList(), crosssellprods, holder.nodeDic[keyo].node, smallSize, bigSize, labels, height, width, length);
                var associatedProduct = await createMultiProducts(holder.nodeDic[keyo].url, grandParent, sampleProduct, relprods.ToList(), crosssellprods, holder.nodeDic[keyo].node, smallSize, bigSize, labels, height, width, length);
                //var associatedProduct = createProduct(holder.nodeDic[keyo].url, parentProduct, sampleProduct, holder.nodeDic[keyo].node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
                // addAssociaterProduct(associatedProduct, parentProduct, unitlabel);
                await addAssociaterProduct(associatedProduct, grandParent, unitlabel);

            }

        }



        public async Task ProcessList(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<string> smallSize, List<string> bigSize, Dictionary<int, labelHolder> labels, string smalllabel, string biglabel, string unitlabel)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var relprods = await _productService.GetRelatedProductsByProductId1Async(sampleProduct.Id);
             var crossselprods = await _productService.GetCrossSellProductsByProductId1Async(sampleProduct.Id);
            var parentProduct = await createParentProduct(key, grandParent, sampleProduct, relprods.ToList(), crossselprods.ToList(), holder.node, smallSize, bigSize);
            var nodeDicKeysSorted = holder.nodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                var associatedProduct = await createSingleProduct(holder.nodeDic[keyo].url, parentProduct, sampleProduct, relprods.ToList(), crossselprods.ToList(),holder.nodeDic[keyo].node, smallSize, bigSize,labels, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer,"","","");
                await addAssociaterProduct(associatedProduct, parentProduct, unitlabel);

            }
           // var associatedProduct2 = createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, "per 700 feet reel", "per 700 feet reel", "X700", " X 700' ", " 700 feet reel - ");
           // addAssociaterProduct(associatedProduct2, parentProduct, "per 700 feet reel");

        }

        public async Task ProcessList2(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var relprods = await _productService.GetRelatedProductsByProductId1Async(sampleProduct.Id);
            var crossselprods = await _productService.GetCrossSellProductsByProductId1Async(sampleProduct.Id);
            var parentProduct = await createParentProduct(key, grandParent, sampleProduct, relprods.ToList(), crossselprods.ToList(), holder.node, smallSize, bigSize);
            var associatedProduct = await createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
            await addAssociaterProduct(associatedProduct, parentProduct, unitlabel);
            var associatedProduct2 = await createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, "per 12.5 feet length", "per 12.5 feet length", "X12.5", " X 12.5' ", " 12 feet 6 inches length - ");
            await addAssociaterProduct(associatedProduct2, parentProduct, "per 12.5 feet length");
             var associatedProduct3 = await createProduct(key, parentProduct, sampleProduct, holder.node, smallSize, bigSize, smalllabel, biglabel, "per 50 feet length", "per 50 feet length", "50", " X 50' ", " 50 feet length - ");
            await addAssociaterProduct(associatedProduct3, parentProduct, "per 50 feet length");

           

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

        public async Task ProcessList3(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            string unitLabel = "each";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var parentProduct = await createParentProduct2(key, grandParent, sampleProduct, holder.node, smallSize, bigSize);
            var nodeDicKeysSorted = holder.nodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                var associatedProduct = await createProduct2(holder.nodeDic[keyo].url, parentProduct, sampleProduct, holder.nodeDic[keyo].node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
                await addAssociaterProduct(associatedProduct, parentProduct, unitlabel);

            }
        }
        public async Task ProcessList4(string key, TempProdHolder holder, Product grandParent, Product sampleProduct, List<string> smallSize, List<string> bigSize, string smalllabel, string biglabel, string unitlabel)
        {
            string unitLabel = "per foot";
            string appender = "X1";
            string sizer = " X 1' ";
            string bigSizer = " by the foot - ";
            var relprods = await _productService.GetRelatedProductsByProductId1Async(sampleProduct.Id);
            var crossselprods = await _productService.GetCrossSellProductsByProductId1Async(sampleProduct.Id);
            var parentProduct = await createParentProduct(key, grandParent, sampleProduct, relprods.ToList(), crossselprods.ToList(), holder.node, smallSize, bigSize);
            var nodeDicKeysSorted = holder.nodeDic.Keys.OrderBy(k => k).ToList();
            foreach (var keyo in nodeDicKeysSorted)
            {
                var associatedProduct = await createProduct(holder.nodeDic[keyo].url, parentProduct, sampleProduct, holder.nodeDic[keyo].node, smallSize, bigSize, smalllabel, biglabel, unitlabel, unitLabel, appender, sizer, bigSizer);
                await addAssociaterProduct(associatedProduct, parentProduct, unitlabel);

            }
        }


        public async Task<int> fixUrls()
        {
            int[] arr = new int[243 - 170];
            for(int i = 170;i < 243; i++)
            {
                arr[i - 170] = i;
            }

            int ret = 0;
            var prods = await _productService.SearchProductsAsync();
           // var prod2s = prods.Where(p => p.ParentGroupedProductId != 0 && p.PackageQuantity == 0 && p.DistributorPageUrl != null).ToList();

            foreach(var prod in prods)
            {
                
             
                // string seName = prod.ValidateSeName("", prod.Name, true);
               // _urlRecordService.SaveSlug(prod, seName, 0);

            }

            return ret;

        }
    }
}