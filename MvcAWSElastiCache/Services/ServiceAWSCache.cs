using MvcAWSElastiCache.Models;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace MvcAWSElastiCache.Services
{
    public class ServiceAwsCache
    {
        private IDatabase cache;

        public ServiceAwsCache()
        {
            this.cache = Helpers.HelperCache.Connection.GetDatabase();
        }

        public async Task<List<Coche>> GetCochesAsync()
        {
            string jsonCoches = await this.cache.StringGetAsync("favoritos");
            if (jsonCoches == null)
            {
                return null;

            }
            else
            {
                List<Coche> coches = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Coche>>(jsonCoches);
                return coches;
            }
        }

        public async Task AddFavoritoAsync(Coche coche)
        {
            List<Coche> coches = await this.GetCochesAsync();
            if (coches == null)
            {
                coches = new List<Coche>();
            }
            coches.Add(coche);
            string jsonCoches = JsonConvert.SerializeObject(coches);
            await this.cache.StringSetAsync("favoritos", jsonCoches, TimeSpan.FromMinutes(30));
        }

        public async Task DeleteCocheAsync(int idCoche)
        {
            List<Coche> coches = await this.GetCochesAsync();
            if (coches != null)
            {
                Coche cocheDelete = coches.FirstOrDefault(c => c.IdCoche == idCoche);
                coches.Remove(cocheDelete);
                if(coches.Count == 0)
                {
                    await this.cache.KeyDeleteAsync("favoritos");
                }
                else
                {
                    string jsonCoches = JsonConvert.SerializeObject(coches);
                    await this.cache.StringSetAsync("favoritos", jsonCoches, TimeSpan.FromMinutes(30));
                }
            } 
        }


    }
}
