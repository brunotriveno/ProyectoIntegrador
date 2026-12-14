USE master;
GO

IF DB_ID(N'AlbergueGatitos') IS NOT NULL
BEGIN
    PRINT 'AlbergueGatitos ya existe. No se modificara la base existente.';
    SET NOEXEC ON;
END;
GO

CREATE DATABASE [AlbergueGatitos];
GO

USE [AlbergueGatitos]
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO
CREATE TABLE [dbo].[ADOPCION](
	[id_adopcion] [int] IDENTITY(1,1) NOT NULL,
	[fecha_adopcion] [date] NOT NULL,
	[nombre_adoptante] [varchar](100) NOT NULL,
	[contacto_adoptante] [varchar](30) NOT NULL,
	[id_gato] [int] NOT NULL,
	[id_solicitud] [int] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_adopcion] ASC
)
)
GO
CREATE TABLE [dbo].[ALBERGUE](
	[id_albergue] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[direccion] [varchar](150) NOT NULL,
	[telefono] [varchar](20) NULL,
	[correo] [varchar](100) NULL,
PRIMARY KEY CLUSTERED
(
	[id_albergue] ASC
)
)
GO
CREATE TABLE [dbo].[ALIMENTO](
	[id_alimento] [int] IDENTITY(1,1) NOT NULL,
	[tipo_alimento] [varchar](100) NOT NULL,
	[unidad_medida] [varchar](30) NOT NULL,
	[fecha_vencimiento] [date] NULL,
PRIMARY KEY CLUSTERED
(
	[id_alimento] ASC
)
)
GO
CREATE TABLE [dbo].[ALMACEN](
	[id_almacen] [int] NOT NULL,
	[cantidad_kg] [decimal](12, 2) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_almacen] ASC
)
)
GO
CREATE TABLE [dbo].[DONACION](
	[id_donacion] [int] IDENTITY(1,1) NOT NULL,
	[fecha_hora] [datetime] NOT NULL,
	[tipo_donacion] [varchar](50) NOT NULL,
	[monto] [decimal](10, 2) NULL,
	[descripcion] [varchar](200) NULL,
	[id_donador] [int] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_donacion] ASC
)
)
GO
CREATE TABLE [dbo].[DONADOR](
	[id_donador] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[telefono] [varchar](20) NULL,
	[email] [varchar](100) NULL,
PRIMARY KEY CLUSTERED
(
	[id_donador] ASC
)
)
GO
CREATE TABLE [dbo].[GATOS](
	[id_gato] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[edad] [int] NULL,
	[sexo] [varchar](20) NULL,
	[enfermedad] [varchar](150) NULL,
	[fecha_ingreso] [date] NULL,
	[vacunado] [bit] NULL,
	[esterilizado] [bit] NULL,
	[id_albergue] [int] NOT NULL,
	[codigo_gato] [varchar](20) NOT NULL,
	[estado_adopcion] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_gato] ASC
)
)
GO
CREATE TABLE [dbo].[MOVIMIENTO_INVENTARIO](
	[id_movimiento] [int] IDENTITY(1,1) NOT NULL,
	[fecha_hora] [datetime] NOT NULL,
	[tipo_movimiento] [varchar](20) NOT NULL,
	[cantidad] [decimal](10, 2) NOT NULL,
	[motivo] [varchar](150) NOT NULL,
	[id_alimento] [int] NOT NULL,
	[id_voluntario] [int] NULL,
	[id_donacion] [int] NULL,
	[stock_anterior] [decimal](12, 2) NULL,
	[stock_final] [decimal](12, 2) NULL,
PRIMARY KEY CLUSTERED
(
	[id_movimiento] ASC
)
)
GO
CREATE TABLE [dbo].[SOLICITUD](
	[id_solicitud] [int] IDENTITY(1,1) NOT NULL,
	[tipo_solicitud] [varchar](30) NOT NULL,
	[fecha_solicitud] [datetime] NOT NULL,
	[nombre_solicitante] [varchar](100) NOT NULL,
	[telefono] [varchar](20) NULL,
	[correo] [varchar](100) NULL,
	[descripcion] [varchar](250) NULL,
	[estado] [varchar](20) NOT NULL,
	[observacion_admin] [varchar](250) NULL,
	[fecha_respuesta] [datetime] NULL,
	[id_gato] [int] NULL,
PRIMARY KEY CLUSTERED
(
	[id_solicitud] ASC
)
)
GO
CREATE TABLE [dbo].[VOLUNTARIO](
	[id_voluntario] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[telefono] [varchar](20) NULL,
	[email] [varchar](100) NULL,
	[fecha_ingreso] [date] NOT NULL,
	[actividad] [varchar](150) NOT NULL,
	[id_albergue] [int] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[id_voluntario] ASC
)
)
GO
SET IDENTITY_INSERT [dbo].[ALBERGUE] ON

INSERT [dbo].[ALBERGUE] ([id_albergue], [nombre], [direccion], [telefono], [correo]) VALUES (1, N'Mishin Cine Cafe', N'Calle Colombia 1355, Cochabamba', N'79773914', NULL)
SET IDENTITY_INSERT [dbo].[ALBERGUE] OFF
GO
SET IDENTITY_INSERT [dbo].[ALIMENTO] ON

INSERT [dbo].[ALIMENTO] ([id_alimento], [tipo_alimento], [unidad_medida], [fecha_vencimiento]) VALUES (1, N'Croquetas', N'Kg', NULL)
SET IDENTITY_INSERT [dbo].[ALIMENTO] OFF
GO
INSERT [dbo].[ALMACEN] ([id_almacen], [cantidad_kg]) VALUES (1, CAST(0.00 AS Decimal(12, 2)))
GO
SET IDENTITY_INSERT [dbo].[GATOS] ON

INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (1, N'Mamy', NULL, N'Hembra', NULL, NULL, NULL, NULL, 1, N'GAT001', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (2, N'Taranjosito', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT002', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (3, N'Nena de Mamy', NULL, N'Hembra', NULL, NULL, NULL, NULL, 1, N'GAT003', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (4, N'Bebe beis', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT004', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (5, N'Batman', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT005', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (6, N'Bebote (Lémur)', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT006', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (7, N'Figaro', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT007', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (8, N'Bebote de Mamy', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT008', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (9, N'Cleo', 1, N'Hembra', NULL, NULL, NULL, NULL, 1, N'GAT009', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (10, N'Pulguita', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT010', N'Adoptado')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (11, N'Luna', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT011', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (12, N'Che', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT012', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (13, N'Golda', 2, NULL, NULL, NULL, NULL, NULL, 1, N'GAT013', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (14, N'Cerquilla', NULL, N'Hembra', NULL, NULL, NULL, NULL, 1, N'GAT014', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (15, N'Picolino', 0, N'Macho', NULL, NULL, NULL, 1, 1, N'GAT015', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (16, N'Malita Mayor', 0, NULL, NULL, NULL, 1, 1, 1, N'GAT016', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (17, N'Pelusa', 0, NULL, NULL, NULL, 1, 1, 1, N'GAT017', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (18, N'Negrita', 0, N'Hembra', NULL, NULL, 1, 1, 1, N'GAT018', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (19, N'Negrito', NULL, N'Macho', NULL, NULL, NULL, NULL, 1, N'GAT019', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (20, N'Clefy', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT020', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (21, N'Orejones', 0, NULL, NULL, NULL, NULL, NULL, 1, N'GAT021', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (22, N'Señora Gata Chismosa', NULL, N'Hembra', NULL, NULL, NULL, NULL, 1, N'GAT022', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (23, N'Mamita', NULL, N'Hembra', NULL, NULL, NULL, NULL, 1, N'GAT023', N'Disponible')
INSERT [dbo].[GATOS] ([id_gato], [nombre], [edad], [sexo], [enfermedad], [fecha_ingreso], [vacunado], [esterilizado], [id_albergue], [codigo_gato], [estado_adopcion]) VALUES (24, N'Gatito rescatado', NULL, NULL, NULL, NULL, NULL, NULL, 1, N'GAT024', N'Disponible')
SET IDENTITY_INSERT [dbo].[GATOS] OFF
GO
ALTER TABLE [dbo].[ADOPCION] ADD UNIQUE NONCLUSTERED
(
	[id_gato] ASC
)
GO
ALTER TABLE [dbo].[ADOPCION] ADD  CONSTRAINT [UQ_Adopcion_Solicitud] UNIQUE NONCLUSTERED
(
	[id_solicitud] ASC
)
GO
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Donador_Email] ON [dbo].[DONADOR]
(
	[email] ASC
)
WHERE ([email] IS NOT NULL)

GO
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Donador_Telefono] ON [dbo].[DONADOR]
(
	[telefono] ASC
)
WHERE ([telefono] IS NOT NULL)

GO
ALTER TABLE [dbo].[GATOS] ADD  CONSTRAINT [UQ_Gatos_Codigo] UNIQUE NONCLUSTERED
(
	[codigo_gato] ASC
)
GO
ALTER TABLE [dbo].[ADOPCION] ADD  DEFAULT (getdate()) FOR [fecha_adopcion]
GO
ALTER TABLE [dbo].[ALMACEN] ADD  DEFAULT ((0)) FOR [cantidad_kg]
GO
ALTER TABLE [dbo].[DONACION] ADD  DEFAULT (getdate()) FOR [fecha_hora]
GO
ALTER TABLE [dbo].[GATOS] ADD  DEFAULT (getdate()) FOR [fecha_ingreso]
GO
ALTER TABLE [dbo].[GATOS] ADD  DEFAULT ((0)) FOR [vacunado]
GO
ALTER TABLE [dbo].[GATOS] ADD  DEFAULT ((0)) FOR [esterilizado]
GO
ALTER TABLE [dbo].[GATOS] ADD  CONSTRAINT [DF_Gatos_Estado]  DEFAULT ('Disponible') FOR [estado_adopcion]
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO] ADD  DEFAULT (getdate()) FOR [fecha_hora]
GO
ALTER TABLE [dbo].[SOLICITUD] ADD  DEFAULT (getdate()) FOR [fecha_solicitud]
GO
ALTER TABLE [dbo].[SOLICITUD] ADD  DEFAULT ('Pendiente') FOR [estado]
GO
ALTER TABLE [dbo].[VOLUNTARIO] ADD  DEFAULT (getdate()) FOR [fecha_ingreso]
GO
ALTER TABLE [dbo].[ADOPCION]  WITH CHECK ADD FOREIGN KEY([id_gato])
REFERENCES [dbo].[GATOS] ([id_gato])
GO
ALTER TABLE [dbo].[ADOPCION]  WITH CHECK ADD  CONSTRAINT [FK_Adopcion_Solicitud] FOREIGN KEY([id_solicitud])
REFERENCES [dbo].[SOLICITUD] ([id_solicitud])
GO
ALTER TABLE [dbo].[ADOPCION] CHECK CONSTRAINT [FK_Adopcion_Solicitud]
GO
ALTER TABLE [dbo].[DONACION]  WITH CHECK ADD FOREIGN KEY([id_donador])
REFERENCES [dbo].[DONADOR] ([id_donador])
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD FOREIGN KEY([id_albergue])
REFERENCES [dbo].[ALBERGUE] ([id_albergue])
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD FOREIGN KEY([id_alimento])
REFERENCES [dbo].[ALIMENTO] ([id_alimento])
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD FOREIGN KEY([id_donacion])
REFERENCES [dbo].[DONACION] ([id_donacion])
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD FOREIGN KEY([id_voluntario])
REFERENCES [dbo].[VOLUNTARIO] ([id_voluntario])
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD  CONSTRAINT [FK_Solicitud_Gatos] FOREIGN KEY([id_gato])
REFERENCES [dbo].[GATOS] ([id_gato])
GO
ALTER TABLE [dbo].[SOLICITUD] CHECK CONSTRAINT [FK_Solicitud_Gatos]
GO
ALTER TABLE [dbo].[VOLUNTARIO]  WITH CHECK ADD FOREIGN KEY([id_albergue])
REFERENCES [dbo].[ALBERGUE] ([id_albergue])
GO
ALTER TABLE [dbo].[ADOPCION]  WITH CHECK ADD CHECK  ((len(Trim([contacto_adoptante]))>(0)))
GO
ALTER TABLE [dbo].[ADOPCION]  WITH CHECK ADD CHECK  (([fecha_adopcion]<=CONVERT([date],getdate())))
GO
ALTER TABLE [dbo].[ADOPCION]  WITH CHECK ADD CHECK  ((len(Trim([nombre_adoptante]))>(0)))
GO
ALTER TABLE [dbo].[ALBERGUE]  WITH CHECK ADD CHECK  (([correo] IS NULL OR [correo] like '_%@_%._%' AND NOT [correo] like '% %'))
GO
ALTER TABLE [dbo].[ALBERGUE]  WITH CHECK ADD CHECK  ((len(Trim([direccion]))>(0)))
GO
ALTER TABLE [dbo].[ALBERGUE]  WITH CHECK ADD CHECK  ((len(Trim([nombre]))>(0)))
GO
ALTER TABLE [dbo].[ALBERGUE]  WITH CHECK ADD CHECK  (([telefono] IS NULL OR len([telefono])>=(7) AND len([telefono])<=(15) AND NOT [telefono] like '%[^0-9]%'))
GO
ALTER TABLE [dbo].[ALIMENTO]  WITH CHECK ADD CHECK  ((len(Trim([tipo_alimento]))>(0)))
GO
ALTER TABLE [dbo].[ALIMENTO]  WITH CHECK ADD CHECK  (([unidad_medida]='Unidades' OR [unidad_medida]='Litros' OR [unidad_medida]='Gramos' OR [unidad_medida]='Kg'))
GO
ALTER TABLE [dbo].[ALMACEN]  WITH CHECK ADD CHECK  (([cantidad_kg]>=(0)))
GO
ALTER TABLE [dbo].[ALMACEN]  WITH CHECK ADD CHECK  (([id_almacen]=(1)))
GO
ALTER TABLE [dbo].[DONACION]  WITH CHECK ADD CHECK  (([tipo_donacion]='Monetaria' AND [monto] IS NOT NULL AND [monto]>(0) OR [tipo_donacion]='Material' AND [monto] IS NULL AND [descripcion] IS NOT NULL AND len(Trim([descripcion]))>(0)))
GO
ALTER TABLE [dbo].[DONACION]  WITH CHECK ADD CHECK  (([descripcion] IS NULL OR len(Trim([descripcion]))>(0)))
GO
ALTER TABLE [dbo].[DONACION]  WITH CHECK ADD CHECK  (([fecha_hora]<=getdate()))
GO
ALTER TABLE [dbo].[DONACION]  WITH CHECK ADD CHECK  (([tipo_donacion]='Material' OR [tipo_donacion]='Monetaria'))
GO
ALTER TABLE [dbo].[DONADOR]  WITH CHECK ADD CHECK  (([email] IS NULL OR [email] like '_%@_%._%' AND NOT [email] like '% %' AND NOT [email] like '%@%@%' AND NOT [email] like '%..%'))
GO
ALTER TABLE [dbo].[DONADOR]  WITH CHECK ADD CHECK  ((len(Trim(replace(replace(replace([nombre],char((9)),''),char((10)),''),char((13)),'')))>(0)))
GO
ALTER TABLE [dbo].[DONADOR]  WITH CHECK ADD CHECK  (([telefono] IS NULL OR len([telefono])>=(7) AND len([telefono])<=(15) AND NOT [telefono] like '%[^0-9]%' OR left([telefono],(1))='+' AND (len([telefono])>=(8) AND len([telefono])<=(16)) AND NOT substring([telefono],(2),(20)) like '%[^0-9]%'))
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD CHECK  (([edad]>=(0) AND [edad]<=(35)))
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD CHECK  (([enfermedad] IS NULL OR len(Trim([enfermedad]))>(0)))
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD CHECK  (([fecha_ingreso]<=CONVERT([date],getdate())))
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD CHECK  ((len(Trim([nombre]))>(0)))
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD CHECK  (([sexo]='Hembra' OR [sexo]='Macho'))
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD  CONSTRAINT [CK_Gatos_Codigo] CHECK  ((len(Trim([codigo_gato]))>(0)))
GO
ALTER TABLE [dbo].[GATOS] CHECK CONSTRAINT [CK_Gatos_Codigo]
GO
ALTER TABLE [dbo].[GATOS]  WITH CHECK ADD  CONSTRAINT [CK_Gatos_EstadoAdopcion] CHECK  (([estado_adopcion]='Adoptado' OR [estado_adopcion]='En proceso' OR [estado_adopcion]='Disponible'))
GO
ALTER TABLE [dbo].[GATOS] CHECK CONSTRAINT [CK_Gatos_EstadoAdopcion]
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD CHECK  (([cantidad]>(0)))
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD CHECK  (([fecha_hora]<=getdate()))
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD CHECK  ((len(Trim([motivo]))>(0)))
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD CHECK  (([tipo_movimiento]='Salida' OR [tipo_movimiento]='Entrada'))
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD CHECK  (([id_donacion] IS NULL OR [tipo_movimiento]='Entrada'))
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO]  WITH CHECK ADD  CONSTRAINT [CK_Movimiento_Stock] CHECK  (([stock_anterior] IS NULL AND [stock_final] IS NULL OR [stock_anterior] IS NOT NULL AND [stock_final] IS NOT NULL AND [stock_anterior]>=(0) AND [stock_final]>=(0)))
GO
ALTER TABLE [dbo].[MOVIMIENTO_INVENTARIO] CHECK CONSTRAINT [CK_Movimiento_Stock]
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([fecha_respuesta] IS NULL OR CONVERT([date],[fecha_respuesta])>=CONVERT([date],[fecha_solicitud]) AND [fecha_respuesta]<=getdate()))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([estado]='Pendiente' AND [fecha_respuesta] IS NULL AND [observacion_admin] IS NULL OR ([estado]='Rechazada' OR [estado]='Aprobada') AND [fecha_respuesta] IS NOT NULL))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([correo] IS NULL OR [correo] like '_%@_%._%' AND NOT [correo] like '% %' AND NOT [correo] like '%@%@%' AND NOT [correo] like '%..%'))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([descripcion] IS NULL OR len(Trim([descripcion]))>(0)))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([estado]='Rechazada' OR [estado]='Aprobada' OR [estado]='Pendiente'))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  ((CONVERT([date],[fecha_solicitud])<=CONVERT([date],getdate())))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  ((len(Trim(replace(replace(replace([nombre_solicitante],char((9)),''),char((10)),''),char((13)),'')))>(0)))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([observacion_admin] IS NULL OR len(Trim([observacion_admin]))>(0)))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([telefono] IS NULL OR len([telefono])>=(7) AND len([telefono])<=(15) AND NOT [telefono] like '%[^0-9]%' OR left([telefono],(1))='+' AND (len([telefono])>=(8) AND len([telefono])<=(16)) AND NOT substring([telefono],(2),(20)) like '%[^0-9]%'))
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD CHECK  (([tipo_solicitud]='Voluntariado' OR [tipo_solicitud]='Donación' OR [tipo_solicitud]='Adopción'))
GO
ALTER TABLE [dbo].[VOLUNTARIO]  WITH CHECK ADD CHECK  ((len(Trim([actividad]))>(0)))
GO
ALTER TABLE [dbo].[VOLUNTARIO]  WITH CHECK ADD CHECK  (([email] IS NULL OR [email] like '_%@_%._%' AND NOT [email] like '% %'))
GO
ALTER TABLE [dbo].[VOLUNTARIO]  WITH CHECK ADD CHECK  (([fecha_ingreso]<=CONVERT([date],getdate())))
GO
ALTER TABLE [dbo].[VOLUNTARIO]  WITH CHECK ADD CHECK  ((len(Trim([nombre]))>(0)))
GO
ALTER TABLE [dbo].[VOLUNTARIO]  WITH CHECK ADD CHECK  (([telefono] IS NULL OR len([telefono])>=(7) AND len([telefono])<=(15) AND NOT [telefono] like '%[^0-9]%'))
GO

SET NOEXEC OFF;
GO
