using Microsoft.EntityFrameworkCore;
using Mozaika.Model.Database;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mozaika.Service
{
    public static class DbService
    {
        private static AppDbContext _context = new AppDbContext();

        public static decimal GetSum(int productId)
        {
            try
            {
                var materialProducts = _context.MaterialProducts.Include(x=>x.Material).Where(x => x.ProductId == productId);
                return materialProducts.Sum(x => x.Quantity * x.Material.CostPerUnit);
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return 0;
            }
        }

        public static List<Product> GetProducts()
        {
            try
            {
                var products = _context.Products.Include(x => x.ProductType).ToList();
                return products;
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return null!;
            }
        }

        public static Product GetProductByName(string name)
        {
            try
            {
                var product = _context.Products.FirstOrDefault(x => x.Name == name);
                return product!;
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return null!;
            }
        }

        public static List<ProductType> GetProductTypes()
        {
            try
            {
                var types = _context.ProductTypes.ToList();
                return types;
            }
            catch(Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return null!;
            }
        }

        public static void UpdateProduct(Product product, List<MaterialProduct> materialProducts)
        {
            try
            {
                var oldProduct = _context.Products.Local.FirstOrDefault(x => x.Id == product.Id);
                _context.Entry(oldProduct!).State = EntityState.Detached;
                _context.Products.Update(product);

                var materials = _context.MaterialProducts.Where(x => x.ProductId == product.Id);
                _context.RemoveRange(materials);
                _context.SaveChanges();
                _context.MaterialProducts.AddRange(materialProducts);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
            }
        }

        public static void AddProduct(Product product, List<MaterialProduct> materials)
        {
            try
            {
                var existing = _context.Products.FirstOrDefault(x => x.Name == product.Name);
                if (existing != null) throw new Exception("Данное название уже занято");
                _context.Add(product);
                _context.SaveChanges();
                var newProductId = _context.Products.FirstOrDefault(x => x.Name == product.Name)!.Id;
                
                foreach(var i in materials)
                {
                    i.ProductId = newProductId; 
                }
                _context.MaterialProducts.AddRange(materials);
                
                _context.SaveChanges();
            }
            catch(Exception ex )
            {
                ErrorMessageService.ShowError(ex.Message);
            }
        }

        public static List<Material> GetMaterials()
        {
            try
            {
                var materials = _context.Materials.ToList(); 
                return materials;
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return null!;
            }
        }

        public static List<MaterialProduct> GetMaterialProducts(int productId)
        {
            try
            {
                var materialProducts = _context.MaterialProducts.Include(x => x.Product).Include(x => x.Material).Where(x => x.ProductId == productId).ToList();
                return materialProducts;
            }
            catch (Exception ex)
            {
                ErrorMessageService.ShowError(ex.Message);
                return null!;
            }
        }
    }
}
