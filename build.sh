#!/bin/bash
dotnet run -f net11.0 --project Build -- -p integrationTests=true -p version=1.0.0-beta check
