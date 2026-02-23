go# Clean Slate Framework - Quick Start Guide

## 🚀 **One-Click Setup and Testing**

I've created a complete setup script that will handle everything for you automatically. Here's how to get started:

## 📋 **Step-by-Step Instructions**

### **Step 1: Download .NET 8.0 SDK**
Since the framework requires .NET 8.0, you need to install it first:

1. **Click this link**: [Download .NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **Download the Windows x64 SDK** (not just the runtime)
3. **Run the installer** with administrator privileges
4. **Restart your computer** after installation

### **Step 2: Run the Setup Script**
Once .NET is installed:

1. **Navigate to the CleanSlate-Framework folder**
2. **Double-click on `SETUP_AND_RUN.bat`**
3. **The script will automatically**:
   - Check if .NET is installed
   - Build all 10 projects
   - Run integration tests
   - Start the Clean Slate Framework in testing mode

## 🎯 **What the Script Does**

### **Automatic Checks**
- ✅ Verifies .NET 8.0 SDK is installed
- ✅ Confirms all framework files are present
- ✅ Checks build environment

### **Build Process**
- 🏗️ Builds all 10 projects in the solution
- 🧪 Runs comprehensive integration tests
- ✅ Validates framework integrity

### **Testing Mode**
- 🚀 Launches the Clean Slate Framework UI
- 📊 Shows real-time system status
- 🎮 Provides interactive testing interface

## 🖥️ **What You'll See**

### **Main Dashboard**
- **System Status**: Shows all services are operational
- **Identity Vault**: Create and manage identity profiles
- **Network Controls**: Randomize MAC addresses, flush DNS
- **Forensic Tools**: Clean browser data, secure file deletion
- **AI Interface**: Natural language commands

### **Testing Features**
- **Create Test Profile**: Try creating a new identity
- **Morph Identity**: Test the identity switching
- **Network Randomization**: Change your MAC address
- **System Sanitization**: Clean temporary files
- **AI Commands**: Try "CleanSlate, morph to new identity"

## 🛠️ **Manual Commands (If Needed)**

If you prefer manual control, here are the commands:

```bash
# Navigate to framework directory
cd "CleanSlate-Framework"

# Build the solution
dotnet build CleanSlate.sln

# Run tests
dotnet test CleanSlate.sln

# Start the application
cd src/CleanSlate.UI
dotnet run
```

## 🚨 **Troubleshooting**

### **If .NET is not found:**
- Reinstall .NET 8.0 SDK from the link above
- Restart your command prompt/PowerShell
- Verify with: `dotnet --version`

### **If build fails:**
- Make sure you're in the correct directory
- Check that all files are present
- Run the setup script again

### **If tests fail:**
- Some test failures may be expected (network operations)
- The framework should still work for basic operations
- Check the test output for specific issues

## 🎮 **Testing the Framework**

Once running, try these commands:

1. **Create a Profile**: 
   - Go to Identity Vault → Create Profile
   - Name it "Test Profile"

2. **Morph Identity**:
   - Click the "Morph" button
   - Watch the system status change

3. **Network Randomization**:
   - Go to Network section
   - Click "Randomize MAC Address"

4. **System Sanitization**:
   - Go to Forensic section
   - Click "Sanitize System"

5. **AI Commands**:
   - Type in the chat box: "CleanSlate, morph to new identity"
   - Watch the AI respond and execute commands

## 📊 **Expected Results**

### **Successful Setup Shows:**
- ✅ All 10 projects build successfully
- ✅ Integration tests pass (or show expected failures)
- ✅ Framework launches without errors
- ✅ All service status lights turn green

### **Framework Status:**
- **Identity Vault**: Operational
- **Network Randomizer**: Operational  
- **Forensic Cleanup**: Operational
- **AI Interface**: Operational
- **Security Services**: Operational

## 🎉 **You're Ready!**

Once the setup script completes successfully, you'll have:

- ✅ **Complete Clean Slate Framework** running
- ✅ **All services operational** and tested
- ✅ **Ready for identity morphing** and system sanitization
- ✅ **AI-powered interface** for natural language commands

## 📞 **Need Help?**

If you encounter any issues:

1. **Check the setup script output** for specific error messages
2. **Verify .NET 8.0 SDK** is properly installed
3. **Ensure you're running as administrator** for hardware operations
4. **Review the DEPLOYMENT.md** file for detailed troubleshooting

## 🏆 **Congratulations!**

You now have one of the most advanced identity morphing and privacy protection frameworks available. The Clean Slate Framework provides enterprise-grade capabilities for complete digital privacy and security.

**Ready to start your privacy journey? Run `SETUP_AND_RUN.bat` and let the framework guide you!** 🚀