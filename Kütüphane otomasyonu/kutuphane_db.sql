-- Veritabanı: `kutuphane_db`
CREATE DATABASE IF NOT EXISTS `kutuphane_db` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `kutuphane_db`;

-- --------------------------------------------------------
-- Tablo yapısı: `kategoriler`
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `kategoriler` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `KategoriAdi` varchar(100) NOT NULL,
  `Aciklama` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Tablo yapısı: `uyeler`
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `uyeler` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Ad` varchar(50) NOT NULL,
  `Soyad` varchar(50) NOT NULL,
  `Telefon` varchar(20) DEFAULT NULL,
  `Eposta` varchar(100) DEFAULT NULL,
  `Adres` varchar(255) DEFAULT NULL,
  `KayitTarihi` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Tablo yapısı: `kitaplar`
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `kitaplar` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `KitapAdi` varchar(150) NOT NULL,
  `Yazar` varchar(100) NOT NULL,
  `KategoriId` int DEFAULT NULL,
  `Yayinevi` varchar(100) DEFAULT NULL,
  `ISBN` varchar(30) DEFAULT NULL,
  `StokAdedi` int DEFAULT 0,
  `EklenmeTarihi` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  KEY `idx_kitaplar_kategori` (`KategoriId`),
  CONSTRAINT `fk_kitaplar_kategori` FOREIGN KEY (`KategoriId`) REFERENCES `kategoriler` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------
-- Tablo yapısı: `oduncislemleri`
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `oduncislemleri` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `KitapId` int NOT NULL,
  `UyeId` int NOT NULL,
  `OduncTarihi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `SonTeslimTarihi` datetime NOT NULL,
  `IadeTarihi` datetime DEFAULT NULL,
  `TeslimEdildi` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`Id`),
  KEY `idx_odunc_kitap` (`KitapId`),
  KEY `idx_odunc_uye` (`UyeId`),
  CONSTRAINT `fk_odunc_kitap` FOREIGN KEY (`KitapId`) REFERENCES `kitaplar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_odunc_uye` FOREIGN KEY (`UyeId`) REFERENCES `uyeler` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
