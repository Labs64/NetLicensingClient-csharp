using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using NetLicensingClient.Entities;
using NetLicensingClient.Utils;

namespace NetLicensingClient
{
    class NetLicensingClient_demo
    {
        static int Main(string[] args)
        {
            bool cleanedUp = true;
            int result = run(ref cleanedUp);
            // Anything left on the shared demo account is a failure too
            return cleanedUp ? result : 1;
        }

        private static void expectRefused(string what, Action validation)
        {
            try
            {
                validation();
            }
            catch (NetLicensingException e)
            {
                Console.WriteLine("Refused as expected ({0}): {1}", what, e.Message);
                return;
            }
            throw new Exception("The validation should have been refused: " + what);
        }

        // A 403 without a NetLicensing message is taken to come from the gateway in front of NetLicensing, which
        // throttles frequent writes to the shared demo account. The assumption, not verified, is that the gateway
        // rejects such a request before NetLicensing handles it, so that repeating it duplicates nothing.
        // A permission error carries a message and is not retried. The waits add up to eleven and a half minutes.
        private static T RetryThrottled<T>(Func<T> call)
        {
            int[] waits = { 30, 60, 120, 240, 240 };
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    return call();
                }
                catch (NetLicensingException e) when (e.statusCode == 403 && e.errorId == null && attempt < waits.Length)
                {
                    Console.WriteLine("Throttled by the gateway, retrying in {0} s", waits[attempt]);
                    System.Threading.Thread.Sleep(TimeSpan.FromSeconds(waits[attempt]));
                }
            }
        }

        private static void RetryThrottled(Action call)
        {
            RetryThrottled(() => { call(); return true; });
        }

        // your own vendor account from the environment, or the public demo account
        private static string Setting(string name, string fallback)
        {
            string value = Environment.GetEnvironmentVariable(name);
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        private static int run(ref bool cleanedUp)
        {
            Context context = new Context();
            context.baseUrl = Setting("NETLICENSING_BASE_URL", "https://go.netlicensing.io/core/v2/rest");

            context.username = Setting("NETLICENSING_USERNAME", "demo");
            context.password = Setting("NETLICENSING_PASSWORD", "demo");
            context.securityMode = SecurityMode.BASIC_AUTHENTICATION;

			String randomNumber = randomString(8);

            String demoProductNumber = numberWithPrefix("P", randomNumber);
            String demoProductModuleNumber = numberWithPrefix("PM", randomNumber);
            String demoLicensingModel = Constants.LicensingModel.TryAndBuy.NAME;
            String demoLicenseTemplate1_Number = numberWithPrefix("LT", randomNumber);
            String demoLicenseTemplate1_Name = "Demo Evaluation Period";
            String demoLicenseTemplate1_Type = "FEATURE";
            Decimal demoLicenseTemplate1_Price = 12.50M;
            String demoLicenseTemplate1_Currency = "EUR";
            Boolean demoLicenseTemplate1_Automatic = false;
            Boolean demoLicenseTemplate1_Hidden = false;
            String demoLicenseeNumber = numberWithPrefix("L", randomNumber);
            String demoLicenseNumber = numberWithPrefix("LC", randomNumber);
            String demoLicenseeName = "Demo Licensee";

            try
            {

                #region ****************** Lists

                List<String> licenseTypes = RetryThrottled(() => UtilityService.listLicenseTypes(context));
                ConsoleWriter.WriteList("License Types:", licenseTypes);

                List<String> licensingModels = RetryThrottled(() => UtilityService.listLicensingModels(context));
                ConsoleWriter.WriteList("Licensing Models:", licensingModels);

                #endregion

                #region ****************** Product

                Product newProduct = new Product();
                newProduct.number = demoProductNumber;
                newProduct.name = "Demo product";
                Product product = RetryThrottled(() => ProductService.create(context, newProduct));
                ConsoleWriter.WriteEntity("Added product:", product);

                product = RetryThrottled(() => ProductService.get(context, demoProductNumber));
                ConsoleWriter.WriteEntity("Got product:", product);

                List<Product> products = RetryThrottled(() => ProductService.list(context, null));
                ConsoleWriter.WriteList("Got the following products:", products);

                Product updateProduct = new Product();
                updateProduct.productProperties.Add("Updated property name", "Updated value");
                product = RetryThrottled(() => ProductService.update(context, demoProductNumber, updateProduct));
                ConsoleWriter.WriteEntity("Updated product:", product);

                RetryThrottled(() => ProductService.delete(context, demoProductNumber, true));
                ConsoleWriter.WriteMsg("Deleted Product!");

                products = RetryThrottled(() => ProductService.list(context, null));
                ConsoleWriter.WriteList("Got the following Products:", products);

                product = RetryThrottled(() => ProductService.create(context, newProduct));
                ConsoleWriter.WriteEntity("Added product again:", product);

                products = RetryThrottled(() => ProductService.list(context, null));
                ConsoleWriter.WriteList("Got the following Products:", products);

                #endregion

                #region ****************** ProductModule

                ProductModule newProductModule = new ProductModule();
                newProductModule.number = demoProductModuleNumber;
                newProductModule.name = "Demo product module";
                newProductModule.licensingModel = demoLicensingModel;
                ProductModule productModule = RetryThrottled(() => ProductModuleService.create(context, demoProductNumber, newProductModule));
                ConsoleWriter.WriteEntity("Added product module:", productModule);

                productModule = RetryThrottled(() => ProductModuleService.get(context, demoProductModuleNumber));
                ConsoleWriter.WriteEntity("Got product module:", productModule);

                List<ProductModule> productModules = RetryThrottled(() => ProductModuleService.list(context, null));
                ConsoleWriter.WriteList("Got the following ProductModules:", productModules);

                ProductModule updateProductModule = new ProductModule();
                updateProductModule.productModuleProperties.Add("Updated property name", "Updated property value");
                productModule = RetryThrottled(() => ProductModuleService.update(context, demoProductModuleNumber, updateProductModule));
                ConsoleWriter.WriteEntity("Updated product module:", productModule);

                RetryThrottled(() => ProductModuleService.delete(context, demoProductModuleNumber, true));
                ConsoleWriter.WriteMsg("Deleted ProductModule!");

                productModules = RetryThrottled(() => ProductModuleService.list(context, null));
                ConsoleWriter.WriteList("Got the following ProductModules:", productModules);

                productModule = RetryThrottled(() => ProductModuleService.create(context, demoProductNumber, newProductModule));
                ConsoleWriter.WriteEntity("Added product module again:", productModule);

                productModules = RetryThrottled(() => ProductModuleService.list(context, null));
                ConsoleWriter.WriteList("Got the following ProductModules:", productModules);

                #endregion

                #region ****************** LicenseTemplate

                LicenseTemplate newLicenseTemplate = new LicenseTemplate();
                newLicenseTemplate.number = demoLicenseTemplate1_Number;
                newLicenseTemplate.name = demoLicenseTemplate1_Name;
                newLicenseTemplate.licenseType = demoLicenseTemplate1_Type;
                newLicenseTemplate.price = demoLicenseTemplate1_Price;
                newLicenseTemplate.currency = demoLicenseTemplate1_Currency;
                newLicenseTemplate.automatic = demoLicenseTemplate1_Automatic;
                newLicenseTemplate.hidden = demoLicenseTemplate1_Hidden;
                ConsoleWriter.WriteEntity("Adding license template:", newLicenseTemplate);
                LicenseTemplate licenseTemplate = RetryThrottled(() => LicenseTemplateService.create(context, demoProductModuleNumber, newLicenseTemplate));
                ConsoleWriter.WriteEntity("Added license template:", licenseTemplate);

                licenseTemplate = RetryThrottled(() => LicenseTemplateService.get(context, demoLicenseTemplate1_Number));
                ConsoleWriter.WriteEntity("Got licenseTemplate:", licenseTemplate);

                List<LicenseTemplate> licenseTemplates = RetryThrottled(() => LicenseTemplateService.list(context, null));
                ConsoleWriter.WriteList("Got the following license templates:", licenseTemplates);

                LicenseTemplate updateLicenseTemplate = new LicenseTemplate();
                updateLicenseTemplate.active = true;
                updateLicenseTemplate.automatic = demoLicenseTemplate1_Automatic; // workaround: at the moment not specified booleans treated as "false"
                updateLicenseTemplate.hidden = demoLicenseTemplate1_Hidden; // workaround: at the moment not specified booleans treated as "false"
                licenseTemplate = RetryThrottled(() => LicenseTemplateService.update(context, demoLicenseTemplate1_Number, updateLicenseTemplate));
                ConsoleWriter.WriteEntity("Updated license template:", licenseTemplate);

                RetryThrottled(() => LicenseTemplateService.delete(context, demoLicenseTemplate1_Number, true));
                ConsoleWriter.WriteMsg("Deleted LicenseTemplate!");

                licenseTemplates = RetryThrottled(() => LicenseTemplateService.list(context, null));
                ConsoleWriter.WriteList("Got the following license templates:", licenseTemplates);

                licenseTemplate = RetryThrottled(() => LicenseTemplateService.create(context, demoProductModuleNumber, newLicenseTemplate));
                ConsoleWriter.WriteEntity("Added license template again:", licenseTemplate);

                licenseTemplates = RetryThrottled(() => LicenseTemplateService.list(context, null));
                ConsoleWriter.WriteList("Got the following license templates:", licenseTemplates);


                #endregion

                #region ****************** Licensee

                Licensee newLicensee = new Licensee();
                newLicensee.number = demoLicenseeNumber;
                Licensee licensee = RetryThrottled(() => LicenseeService.create(context, demoProductNumber, newLicensee));
                ConsoleWriter.WriteEntity("Added licensee:", licensee);

                List<Licensee> licensees = RetryThrottled(() => LicenseeService.list(context, null));
                ConsoleWriter.WriteList("Got the following licensees:", licensees);

                RetryThrottled(() => LicenseeService.delete(context, demoLicenseeNumber, true));
                ConsoleWriter.WriteMsg("Deleted licensee!");

                licensees = RetryThrottled(() => LicenseeService.list(context, null));
                ConsoleWriter.WriteList("Got the following licensees after delete:", licensees);

                licensee = RetryThrottled(() => LicenseeService.create(context, demoProductNumber, newLicensee));
                ConsoleWriter.WriteEntity("Added licensee again:", licensee);

                licensee = RetryThrottled(() => LicenseeService.get(context, demoLicenseeNumber));
                ConsoleWriter.WriteEntity("Got licensee:", licensee);

                Licensee updateLicensee = new Licensee();
                updateLicensee.licenseeProperties.Add("Updated property name", "Updated value");
                licensee = RetryThrottled(() => LicenseeService.update(context, demoLicenseeNumber, updateLicensee));
                ConsoleWriter.WriteEntity("Updated licensee:", licensee);

                licensees = RetryThrottled(() => LicenseeService.list(context, null));
                ConsoleWriter.WriteList("Got the following licensees:", licensees);

                #endregion

                #region ****************** License

                License newLicense = new License();
                newLicense.number = demoLicenseNumber;
                License license = RetryThrottled(() => LicenseService.create(context, demoLicenseeNumber, demoLicenseTemplate1_Number, null, newLicense));
                ConsoleWriter.WriteEntity("Added license:", license);

                List<License> licenses = RetryThrottled(() => LicenseService.list(context, null));
                ConsoleWriter.WriteList("Got the following licenses:", licenses);

                RetryThrottled(() => LicenseService.delete(context, demoLicenseNumber));
                Console.WriteLine("Deleted license");

                licenses = RetryThrottled(() => LicenseService.list(context, null));
                ConsoleWriter.WriteList("Got the following licenses:", licenses);

                license = RetryThrottled(() => LicenseService.create(context, demoLicenseeNumber, demoLicenseTemplate1_Number, null, newLicense));
                ConsoleWriter.WriteEntity("Added license again:", license);

                license = RetryThrottled(() => LicenseService.get(context, demoLicenseNumber));
                ConsoleWriter.WriteEntity("Got license:", license);

                License updateLicense = new License();
                updateLicense.licenseProperties.Add("Updated property name", "Updated value");
                license = RetryThrottled(() => LicenseService.update(context, demoLicenseNumber, null, updateLicense));
                ConsoleWriter.WriteEntity("Updated license:", license);

                #endregion

                #region ****************** PaymentMethod

                List<PaymentMethod> paymentMethods = RetryThrottled(() => PaymentMethodService.list(context));
                ConsoleWriter.WriteList("Got the following payment methods:", paymentMethods);

                #endregion

                #region ****************** Token

                // A key pair for signing validation responses. A real application creates it once,
                // keeps the private key secret and ships only the public key.
                string privateKey, publicKey, publicKeyWrong;
                using (RSA rsa = RSA.Create(2048))
                {
                    privateKey = rsa.ExportPkcs8PrivateKeyPem();
                    publicKey = rsa.ExportSubjectPublicKeyInfoPem();
                }
                using (RSA otherRsa = RSA.Create(2048))
                {
                    publicKeyWrong = otherRsa.ExportSubjectPublicKeyInfoPem();
                }

                //NetLicensing supports API Key Identification to allow limited API access on vendor's behalf.
                //See: https://netlicensing.io/wiki/security for details.
                Token newToken = new Token();
                newToken.tokenType = Constants.Token.TYPE_APIKEY;
                newToken.tokenProperties.Add(Constants.Token.TOKEN_PROP_PRIVATE_KEY, privateKey);
                Token apiKey = RetryThrottled(() => TokenService.create(context, newToken));
                ConsoleWriter.WriteEntity("Created APIKey:", apiKey);
                context.apiKey = apiKey.number;

                Token newShopToken = new Token();
                newShopToken.tokenType = Constants.Token.TYPE_SHOP;
                newShopToken.tokenProperties.Add(Constants.Licensee.LICENSEE_NUMBER, demoLicenseeNumber);
                context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
                Token shopToken = RetryThrottled(() => TokenService.create(context, newShopToken));
                context.securityMode = SecurityMode.BASIC_AUTHENTICATION;
                ConsoleWriter.WriteEntity("Got the following shop token:", shopToken);

                String filter = Constants.Token.TOKEN_TYPE + "=" + Constants.Token.TYPE_SHOP;
                List<Token> tokens = RetryThrottled(() => TokenService.list(context, filter));
                ConsoleWriter.WriteList("Got the following shop tokens:", tokens);

                RetryThrottled(() => TokenService.delete(context, shopToken.number));
                ConsoleWriter.WriteMsg("Deactivated shop token!");

                tokens = RetryThrottled(() => TokenService.list(context, filter));
                ConsoleWriter.WriteList("Got the following shop tokens after deactivate:", tokens);

                #endregion

                #region ****************** Validate

                ValidationParameters validationParameters = new ValidationParameters();
                validationParameters.setLicenseeName(demoLicenseeName);
                validationParameters.setProductNumber(demoProductNumber);
                validationParameters.put(demoProductModuleNumber, "paramKey", "paramValue");

                ValidationResult validationResult = null;
                
                // Validate using Basic Auth
                context.securityMode = SecurityMode.BASIC_AUTHENTICATION;
                validationResult = RetryThrottled(() => LicenseeService.validate(context, demoLicenseeNumber, validationParameters));
                ConsoleWriter.WriteEntity("Validation result (Basic Auth):", validationResult);

                // Validate using APIKey
                context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
                validationResult = RetryThrottled(() => LicenseeService.validate(context, demoLicenseeNumber, validationParameters));
                ConsoleWriter.WriteEntity("Validation result (APIKey):", validationResult);

                // Validate using APIKey signed
                context.publicKey = publicKey;
                validationResult = RetryThrottled(() => LicenseeService.validate(context, demoLicenseeNumber, validationParameters));
                ConsoleWriter.WriteEntity("Validation result (APIKey / signed):", validationResult);

                // A signature that does not match the public key must be refused
                context.publicKey = publicKeyWrong;
                expectRefused("APIKey / wrongly signed",
                    () => RetryThrottled(() => LicenseeService.validate(context, demoLicenseeNumber, validationParameters)));

                // Reset context for futher use
                context.securityMode = SecurityMode.BASIC_AUTHENTICATION;
                context.publicKey = null;

                #endregion

                #region ****************** Offline validation
                // Fetch a signed validation file while online ...
                context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
                validationParameters.setForOfflineUse(true);
                string validationFile = RetryThrottled(() => ValidationService.retrieveValidationFile(context, demoLicenseeNumber, validationParameters));
                validationParameters.setForOfflineUse(false);
                context.securityMode = SecurityMode.BASIC_AUTHENTICATION;

                // ... and check it later without a connection
                Context offlineContext = new Context();
                offlineContext.publicKey = publicKey;

                Console.WriteLine("Offline validation file: {0}", validationFile);

                ValidationResult validationOfflineResult = RetryThrottled(() => ValidationService.validateOffline(offlineContext, validationFile));
                Console.WriteLine("Offline validation result licensee number: {0}", validationOfflineResult.getLicenseeNumber());
                ConsoleWriter.WriteEntity("Offline validation result (Basic Auth):", validationOfflineResult);

                offlineContext.publicKey = publicKeyWrong;

                expectRefused("offline / wrongly signed",
                    () => RetryThrottled(() => ValidationService.validateOffline(offlineContext, validationFile)));

                #endregion

                #region ****************** Transfer

                Licensee transferLicensee = new Licensee();
                transferLicensee.number = "TR" + demoLicenseeNumber;
                transferLicensee.licenseeProperties.Add(Constants.Licensee.PROP_MARKED_FOR_TRANSFER, Boolean.TrueString.ToLower());
                transferLicensee = RetryThrottled(() => LicenseeService.create(context, demoProductNumber, transferLicensee));
                ConsoleWriter.WriteEntity("Added transfer licensee:", transferLicensee);

                License transferLicense = new License();
                transferLicense.number = "LTR" + demoLicenseNumber;
                License newTransferLicense = RetryThrottled(() => LicenseService.create(context, transferLicensee.number, demoLicenseTemplate1_Number, null, transferLicense));
                ConsoleWriter.WriteEntity("Added license for transfer:", newTransferLicense);

                RetryThrottled(() => LicenseeService.transfer(context, licensee.number, transferLicensee.number));

                licenses = RetryThrottled(() => LicenseService.list(context, Constants.Licensee.LICENSEE_NUMBER + "=" + licensee.number));
                ConsoleWriter.WriteList("Got the following licenses after transfer:", licenses);

                Licensee transferLicenseeWithApiKey = new Licensee();
                transferLicenseeWithApiKey.number = "Key" + demoLicenseeNumber;
                transferLicenseeWithApiKey.licenseeProperties.Add(Constants.Licensee.PROP_MARKED_FOR_TRANSFER, Boolean.TrueString.ToLower());
                transferLicenseeWithApiKey = RetryThrottled(() => LicenseeService.create(context, demoProductNumber, transferLicenseeWithApiKey));

                License transferLicenseWithApiKey = new License();
                transferLicenseWithApiKey.number = "Key" + demoLicenseNumber;
                RetryThrottled(() => LicenseService.create(context, transferLicenseeWithApiKey.number, demoLicenseTemplate1_Number, null,
                        transferLicenseWithApiKey));

                context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
                RetryThrottled(() => LicenseeService.transfer(context, licensee.number, transferLicenseeWithApiKey.number));
                context.securityMode = SecurityMode.BASIC_AUTHENTICATION;

                licenses = RetryThrottled(() => LicenseService.list(context, Constants.Licensee.LICENSEE_NUMBER + "=" + licensee.number));
                ConsoleWriter.WriteList("Got the following licenses after transfer:", licenses);

                #endregion

                #region ****************** Transactions

                List<Transaction> transactions = RetryThrottled(() => TransactionService.list(context, Constants.Transaction.SOURCE_SHOP_ONLY + "=" + Boolean.TrueString.ToLower()));
                ConsoleWriter.WriteList("Got the following transactions shop only:", transactions);

                transactions = RetryThrottled(() => TransactionService.list(context, null));
                ConsoleWriter.WriteList("Got the following transactions after transfer:", transactions);

                #endregion

                Console.WriteLine("All done.");

                return 0;
            }
            catch (NetLicensingException e)
            {
                Console.WriteLine("Got NetLicensing exception:");
                Console.WriteLine(e);
            }
            catch (Exception e)
            {
                Console.WriteLine("Got exception:");
                Console.WriteLine(e);
            }
            finally
            {
                try
                {
                    // Cleanup
                    context.securityMode = SecurityMode.BASIC_AUTHENTICATION;

                    // Deactivate APIKey in case this was used (exists)
                    if (!String.IsNullOrEmpty(context.apiKey))
                    {
                        RetryThrottled(() => TokenService.delete(context, context.apiKey));
                    }
                    // Delete test product with all its related items
                    RetryThrottled(() => ProductService.delete(context, demoProductNumber, true));
                }
                catch (NetLicensingException e)
                {
                    cleanedUp = false;
                    Console.WriteLine("Got NetLicensing exception during cleanup:");
                    Console.WriteLine(e);
                }
                catch (Exception e)
                {
                    cleanedUp = false;
                    Console.WriteLine("Got exception during cleanup:");
                    Console.WriteLine(e);
                }
            }

            return 1;
        }

		public static string randomString(int length)
		{
			Random random = new Random();
			const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			return new string(Enumerable.Repeat(chars, length)
			  .Select(s => s[random.Next(s.Length)]).ToArray());
		}

		private static String numberWithPrefix(String prefix, String number)
		{
			return "DEMO-"+prefix+number;
		}

    }
}
