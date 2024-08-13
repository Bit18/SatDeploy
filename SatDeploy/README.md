# SatDeploy
- **(Done)** 1. Deployment of all computers at once.
	- a. Setting up dev environment
		There is a clear division between deployment application files and development files, through a Dev folder where all lua code is kept.
		In the Dev folder 2 folders Libraries and Applications are created. in which applications and libraries are defined.
	- b. Deployment app recognizes libraries and applications
	- c. Deployment app can be used to configure the deployment of applications to computers.
		app recognizes computers (in sat save folder) can only set settings on existing computers.
		if computers are removed settings for that computer are maintained, but colored red. (if computer is moved
	- d. A single button is used to deploy all computers.
- **(Done)** 2. Deployment can be done per computer or for several computers.
	- a. Allow selection of multiple computers to deploy
	- b. Deploy button now determines what is deployed based on selected computers
- **(In Dev)** 3 Deployment app maintains a builds folder
	- a. Deployment no longer builds directly to computers but builds to this builds folder.
	- b. Deployment maintains a datafile per application and library (containing build date/time, version number, etc.)
		make this a lua file (with lua code, self contained class with variables for version, date/time, etc.) so if neccesary in future it can be loaded by computers.
	- c. File comparison determines wether a library or application needs to be built. (no changes, no build, no new version)
	- d. File changes of updated applications and libraries are logged for each build. (which files were changed, and which applications and libraries were built)
	- e. Deployment, after building all new versions, deploys the selected applications and libraries (with their datafiles)
- 4 Additional nice to haves
	- a. Autogenerate code to load libraries.
		so you can just add a library in the config and the library can immediately be used in the application.
		no longer need to set the libraries in config and then manually load them in the code.
		add to datafile as a addition to the version, date/time data. include a auto run inside the code, so when the file is loaded, the libs are automatically loaded?)
		Make the datafile the start point of the application. end of the data file calls init.lua
		need name for data file. (run.lua)