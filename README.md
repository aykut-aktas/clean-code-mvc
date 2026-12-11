# Password Manager

**Password Manager** is a project based on ASP.NET MVC 5, Repository, Autofac, AutoMapper, and SqlSugar. This work contains information about how Core architecture can work on the MVC framework and how to write clean code.

---

**SQL Version:**
Microsoft SQL Server 2019 (RTM-GDR) (KB5068405) - 15.0.2155.2 (X64)
	Oct  7 2025 21:11:52
	Copyright (C) 2019 Microsoft Corporation
	Developer Edition (64-bit) on Windows 10 Home Single Language 10.0 <X64> (Build 26200: ) (Hypervisor)

**I obtained this version using the SQL command.**

> SELECT @@VERSION



In order for the project to establish the correct SQL database connection and work through the SQL database, you need to make adjustments in the **ConnectionString** section within the **web.config** file.

  <connectionStrings>
    <add name="PasswordManagerSQLDb" connectionString="Data Source=_DATABASE_HOST_INFO_;Initial Catalog=_DATABASE_NAME_;User Id=_DATABASE_USERNAME_;Password=_DATABASE_PASSWORD_;Integrated Security=True;" providerName="System.Data.EntityClient"/>
  </connectionStrings>



---

I have created the script files so that you can create and run the SQL scripts of the project on your machine.

Under the **PasswordManager\document\scripts\sql** folder;

- **MVC_Project.sql** --- This SQL script file creates the database. It creates the tables and generates test data for the tables.
- **MVC_Project_Data_Reset.sql** --- This SQL script file deletes the data records in the database. Thus, by resetting all data, you return to the starting point in terms of data.
- **MVC_Project_Full_Backup.bak** --- With this SQL backup file, it is possible to work with the database backup without using the SQL scripts.



---

It helps .NET developers rapidly improve their ASP.NET MVC project development productivity and skills.

I built this project by progressing from fundamentals toward frameworks.

+ ASP.NET MVC 5,
+ Repository,
+ Autofac,
+ AutoMapper
+ SqlSugar

I have provided a usage in this manner with .NET. I am interested in clean architecture and writing clean code.

If you encounter any problems while learning or viewing the source code, or if you have any comments/suggestions,
Please send an email. aykut@aykutaktas.net