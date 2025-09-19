using log4net;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class Service : IService
{
	public RegistrarPersonaResponse RegistrarPersona(RegistrarPersonaRequest ObjRequest)
	{
		log4net.Config.XmlConfigurator.Configure();

		ILog log = log4net.LogManager.GetLogger(typeof(Service));

		log.Info("test");
        try
        {
			Services srv = new Services();
			int IdPersona = srv.RegistraPersona(ObjRequest.Nombre, ObjRequest.Apellido, ObjRequest.Descripcion);
			return new RegistrarPersonaResponse
			{
				ErrorCode = 0,
				IdPersona = IdPersona
			};
        }
        catch (Exception ex)
        {
			log.Error("error", ex);
			return new RegistrarPersonaResponse
			{
				ErrorCode = 0,
				IdPersona = 1001
			};
		}
	
	}
	public string GetData(int value)
	{
		return string.Format("You entered: {0}", value);
	}

	public CompositeType GetDataUsingDataContract(CompositeType composite)
	{
		if (composite == null)
		{
			throw new ArgumentNullException("composite");
		}
		if (composite.BoolValue)
		{
			composite.StringValue += "Suffix";
		}
		return composite;
	}
}
