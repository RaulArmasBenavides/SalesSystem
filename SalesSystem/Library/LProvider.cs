using SalesSystem.Areas.Provider.Models;
using SalesSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalesSystem.Library
{
    public class LProvider : ListObject
    {
        public LProvider(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<InputModelRegister> getTProviders(String valor, int id)
        {
            List<TProviders> listTProviders;
            var providerList = new List<InputModelRegister>();
            if (valor == null && id.Equals(0))
            {
                listTProviders = _context.TProviders.ToList();
            }
            else
            {
                if (id.Equals(0))
                {
                    listTProviders = _context.TProviders.Where(u => u.Provider.StartsWith(valor)
                    || u.Email.StartsWith(valor)).ToList();
                }
                else
                {
                    listTProviders = _context.TProviders.Where(u => u.IdProvider.Equals(id)).ToList();
                }
            }
            if (!listTProviders.Count.Equals(0))
            {
                foreach (var item in listTProviders)
                {
                    providerList.Add(new InputModelRegister
                    {
                        IdProvider = item.IdProvider,
                        Provider = item.Provider,
                        Email = item.Email,
                        Phone = item.Phone,
                        Direction = item.Direction,
                        Image = item.Image,
                    });
                }
            }
            return providerList;
        }
    }
}
