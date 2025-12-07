#!/bin/bash

echo "========================================"
echo "Starting Bookify Backend Server"
echo "========================================"
echo ""
echo "This will start the backend on http://localhost:5151"
echo ""
echo "Press Ctrl+C to stop the server"
echo ""
echo "========================================"
echo ""

cd Bookify
dotnet run --launch-profile http

