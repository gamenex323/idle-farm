## BeanBag ADs Manager
The package support multiple Ads Mediation at the same time. One can use only single Ad mediation too.
For using multiple mediation like IronSource, Applovin Max and Admob at the same time do the following steps:
- Enable **Custom Main Gradle Template**
- Enable **Custom Base Gradle Template**
- Enable **Custom Gradle Properties Template**

If the unity version is <2022.+, do the following changes: 
- Updated the Gradle version to **6.7.1.1**
- In file **baseProjectTemplate** update the Gradle version to this 
  - **classpath 'com.android.tools.build:gradle:4.2.0'**
