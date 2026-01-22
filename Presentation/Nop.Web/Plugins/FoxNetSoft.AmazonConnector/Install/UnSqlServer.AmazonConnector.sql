IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[FNS_AmazonConnector_GetOrders]') AND type in (N'P', N'PC'))
DROP PROCEDURE [FNS_AmazonConnector_GetOrders]
GO
IF  EXISTS (SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[Tri_Update_Product_AmazonConnector]'))
DROP TRIGGER [Tri_Update_Product_AmazonConnector]
GO