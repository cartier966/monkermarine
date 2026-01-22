IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=object_id('[FNS_AmazonShipment]'))
BEGIN
	CREATE TABLE [FNS_AmazonShipment](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[ShipmentId] [int] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO
if (exists(select * from Setting S where S.Name like '%AmazonSettings.ShipmentIds%' and ltrim(rtrim(isnull(S.Value,'')))!=''))
begin
	BEGIN TRY  
		INSERT INTO [FNS_AmazonShipment] (ShipmentId)
		select distinct TC.ShipmentId
		from Setting as S 
		cross apply (
			select CAST(data as int) as ShipmentId
			from [nop_splitstring_to_table](S.Value, ',') as TT
		) as TC
		where S.Name like '%AmazonSettings.ShipmentIds%' and ltrim(rtrim(isnull(S.Value,'')))!=''
	END TRY  
	BEGIN CATCH  
		insert into [Log] (LogLevelId,ShortMessage,FullMessage,IpAddress,CustomerId,PageUrl,ReferrerUrl,CreatedOnUtc)
		values (40, 'Error. Amazon Connector. Can''t upgrade shipment Ids. Check track numbers in Amazon store.',
			'Error. Amazon Connector. Can''t upgrade shipment Ids. Check track numbers in Amazon store.','127.0.0.1',1,'','',Getdate())
	END CATCH  
	update Setting
	set value =''  
	where Name like '%AmazonSettings.ShipmentIds%'
end
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=object_id('[FNS_AmazonPriceQuantity]'))
BEGIN
	CREATE TABLE [FNS_AmazonPriceQuantity](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[ProductId] [int] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
END
GO
