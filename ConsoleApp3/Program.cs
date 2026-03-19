using Microsoft.Extensions.Configuration;
using SalesAnalysis.Data.Entities.cvs;
using SalesAnalysis.Data.Persistence.Connection;
using SalesAnalysis.Data.Persistence.Repository;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var connectionFactory = new DbConnectionFactory(
    config.GetConnectionString("Connection")
);

var fileCustomer = config["FilePaths:Customers"];
var fileProducts = config["FilePaths:Products"];
var fileOrders = config["FilePaths:Orders"];
var fileDetails = config["FilePaths:OrderDetails"];

var readCustomers = new FileReadRepository<Customers>();
var readProducts = new FileReadRepository<Products>();
var readOrders = new FileReadRepository<Orders>();
var readDetails = new FileReadRepository<OrderDetails>();

var locationRepo = new LoadLocationRepository(connectionFactory);
var customerRepo = new LoadCustomerRepository(connectionFactory);
var productRepo = new LoadProductRepository(connectionFactory);
var dateRepo = new LoadDateRepository(connectionFactory);
var factRepo = new LoadSalestRepository(connectionFactory);



var dataCustomer = await readCustomers.ReadFileAsync(fileCustomer);
var dataProducts = await readProducts.ReadFileAsync(fileProducts);
var dataOrders = await readOrders.ReadFileAsync(fileOrders);
var dataDetails = await readDetails.ReadFileAsync(fileDetails);

var locations = locationRepo.loadLocation(dataCustomer);
var dates = dateRepo.loadDate(dataOrders);
productRepo.loadProduct(dataProducts);


customerRepo.loadCustomer(dataCustomer, locations);

factRepo.loadFactSales(
    dataOrders,
    dataDetails,
    dataCustomer,
    locations,
    dates
);

