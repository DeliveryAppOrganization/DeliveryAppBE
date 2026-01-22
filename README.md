# DeliveryApp

## Installation

ASP.NET Core Runtime version 8 is required to run the application.
[Download .Net Core Runtime v8.0.\*\*](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

Run the console and go to the project folder: "./DeliveryAppBE".
Now you have to configure some paremeters. Type this commands below.

```
dotnet user-secrets set "ConnectionStrings:DeliveryAppDB" "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DeliveryApp;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;" --project Delivery.WebAPI
```

```
dotnet user-secrets set "JWT:ValidAudience" "http://localhost:5193" --project Delivery.WebAPI
```

```
dotnet user-secrets set "JWT:ValidIssuer" "http://localhost:5193" --project Delivery.WebAPI
```

```
dotnet user-secrets set "JWT:Secret" "9fzkhnqU2VrJxZHRfFPDWpMFhRsOtGRA" --project Delivery.WebAPI
```

```
dotnet user-secrets set "JWTExtraSettings:TokenExpirySeconds" "4320000000" --project Delivery.WebAPI
```

```
dotnet user-secrets set "JWTExtraSettings:RefreshTokenExpiryMinutes" "3600" --project Delivery.WebAPI
```

Next you have to create a database. To do this, enter the command below :

```
dotnet ef database update --project Delivery.Infrastructure --startup-project Delivery.WebAPI
```

Now you can run the project by typing this command :

```
dotnet run --project Delivery.WebAPI
```

Now project is running.
To stop click ctr+c
