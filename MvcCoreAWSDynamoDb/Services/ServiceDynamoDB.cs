using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using MvcCoreAWSDynamoDb.Models;

namespace MvcCoreAWSDynamoDb.Services
{
    public class ServiceDynamoDB
    {
        private IDynamoDBContext context;

        public ServiceDynamoDB(IDynamoDBContext context)
        {
            this.context = context; 
        }
        public async Task CreateCocheAsync(Coche car)
        {
            await context.SaveAsync(car);
        }
        public async Task DeleteCocheAsync(int idcoche)
        {
            await context.DeleteAsync<Coche>(idcoche);
        }
        public async Task<Coche> GetCocheAsync(int idcoche)
        {
            return await context.LoadAsync<Coche>(idcoche);
        }
        public async Task<List<Coche>> GetCochesAsync()
        {
            ITable tabla = this.context.GetTargetTable<Coche>();
            //LA BBDD NOSQL BO SABEN SI QUEREMOS UNO O 2 O TODOS
            var scaOptions = new ScanOperationConfig();

            var result = tabla.Scan(scaOptions);
            //Results son objetos document y queremos recuperar todos
            List<Document> documentos= await result.GetNextSetAsync();
            //REALIZAMOS LA CONVERSIÓN UTILIZANDO EL CONTEXT

            List<Coche> coches = this.context.FromDocuments<Coche>(documentos).ToList();
            return coches;
        }

        public async Task<List<Coche>> GetCochesMarcaAsync(string marca)
        {
            //condiciones
            List<ScanCondition> conditions = new List<ScanCondition>();
            conditions.Add(new ScanCondition("Marca", ScanOperator.Equal, marca));//Busca en base el objeto,el string es mayuscula porque es el nombre de la propiedad del objeto, no el nombre del campo en la tabla
            //realizamos la consulta
            List<Coche> coches = await this.context.ScanAsync<Coche>(conditions).GetRemainingAsync();
            return coches;
        }
    }
}
