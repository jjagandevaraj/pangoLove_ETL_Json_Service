using Newtonsoft.Json;
//using System.Xml;

public class SerializerService
{
    public string ToJson(object data)
    {
        return JsonConvert.SerializeObject(data, Formatting.Indented);
    }
}
