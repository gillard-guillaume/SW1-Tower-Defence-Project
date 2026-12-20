run:
	dotnet run --project src/TowerDefence.Desktop

test:
	dotnet test

build:
	dotnet build

publish:
	dotnet publish src/TowerDefence.Desktop -c Release -r linux-x64 --self-contained -o publish/linux-x64
	dotnet publish src/TowerDefence.Desktop -c Release -r win-x64 --self-contained -o publish/win-x64
	tar -czf publish/TowerDefence-linux-x64.tar.gz -C publish linux-x64
	cd publish && zip -qr TowerDefence-win-x64.zip win-x64