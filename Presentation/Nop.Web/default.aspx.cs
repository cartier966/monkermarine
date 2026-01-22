using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Mvc;
using HtmlAgilityPack;
using HapCss;
using System.Text.RegularExpressions;

namespace Nop.Web
{ 
    public partial class _default : System.Web.UI.Page
    {
       
       
        protected void Page_Load(object sender, EventArgs e)
        {
           /* string url = urlTxt.Text;
            string exception = excptionTxt.Text;
            var web = new HtmlWeb();
            var doc = web.Load(url);
            IList<HtmlNode> nodes = doc.QuerySelectorAll("div.thumb > ul > li > div.prodDesc a");
            foreach (var node in nodes)
            {
                var weby = new HtmlWeb();
                var itemdoc = weby.Load("https://www.greenlinehose.com/" + node.Attributes["href"].Value);
                var partNods = itemdoc.DocumentNode.QuerySelectorAll("div.product-form input").Where(c => c.Attributes["name"] != null).ToDictionary(x => x.Attributes["name"].Value.ToLower(), x => x);
                if (partNods.ContainsKey("addpnum0"))
                {

                }
            }*/
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string url = urlTxt.Text;
            string exception = excptionTxt.Text;
            var web = new HtmlWeb();
            var doc = web.Load(url);
            IList<HtmlNode> nodes = doc.QuerySelectorAll("div.prodDesc a");
            ProductScrapeHelper psh = new ProductScrapeHelper();
            Char delimiter = ';';
            var smallSizes = smallSize.Text.Split(delimiter).ToList();
            var bigSizes = bigSize.Text.Split(delimiter).ToList();
            // psh.GetTierPrices();
            int productCount = psh.ScrapeMultiProductsNoParent(nodes, exception, smallSizes, bigSizes, smalllabel.Text, biglabel.Text, unitlabel.Text, heighttxt.Text, widthtxt.Text, lengthtxt.Text);
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //  ProductScrapeHelper psh = new ProductScrapeHelper();
            // string initval = excptionTxt.Text.Replace("&nbsp;"," ");
            //  var dolar = Regex.Match(initval, smallSize.Text).Value;
            // var quantity = Regex.Match(initval, @"\d +").Value;
            Double number = new FractionalNumber("3 1/2");
            // int productCount = psh.fixUrls();
            string url = urlTxt.Text;
            string exception = excptionTxt.Text;
           
            var web = new HtmlWeb();
            var doc = web.Load(url);
            var productNode = doc.DocumentNode.QuerySelector("div#content");
            /*var attss = productNode.QuerySelectorAll("div#spectable tr");
            Dictionary<string, string> vals = new Dictionary<string, string>();
            foreach(var att in attss)
            {
                var tds = att.QuerySelectorAll("td");
                if (tds.Count() == 2)
                {
                    vals.Add(tds[0].InnerText.Replace("&nbsp;", "").Substring(0, tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") > -1 ? tds[0].InnerText.Replace("&nbsp;", "").IndexOf(" ") : tds[0].InnerText.Replace("&nbsp;", "").Length).ToLower().Trim(), tds[1].InnerText.Replace("&nbsp;", "").Replace("-", " ").Replace(" in","\"").ToLower().Trim());
                }
            }
            int u = 0;*/
          
           HtmlNode priceBoxNode = productNode.QuerySelector("div.price-box");
          


           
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
                    if (Regex.Match(nod.InnerText.Replace("per 12 ft","per ft"), @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d*)?").Success && Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft").Substring(Regex.Match(nod.InnerText.Replace("per 12 ft", "per ft"), @"\$(([1-9]\d{0,2}(,\d{3})*)|(([1-9]\d*)?\d))(\.\d\d)?").Value.Length).Replace("&nbsp;", " "), @"\d+").Success)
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
            var procnt = prices.Count();
            /* }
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

        }
    }
}