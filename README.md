# Dual N-Back Trainer

A scientifically-backed cognitive training application designed to enhance working memory through dual n-back exercises. Built with modern web technologies including Blazor WebAssembly and ASP.NET Core.

## 🧠 What is Dual N-Back?

Dual N-Back is a cognitive training exercise that has been shown to improve working memory and fluid intelligence. Players must identify when current visual and auditory stimuli match those presented N steps back in the sequence, simultaneously tracking both modalities.

## ✨ Features

### Core Training
- **Configurable N-Back Levels**: Start with 1-back and progress to higher levels
- **Dual Modality Training**: Simultaneous audio (letters) and visual (grid positions) stimuli
- **Flexible Training Modes**: Audio-only, visual-only, or dual-mode training
- **Adaptive Difficulty**: Automatic level progression based on performance
- **Real-time Feedback**: Immediate response feedback and accuracy tracking

### User Experience
- **Modern Responsive Design**: Clean, distraction-free interface
- **Customizable Settings**: Adjust sequence length, timing, and difficulty
- **Progress Tracking**: Detailed statistics and performance analytics
- **Session Management**: Pause, resume, and stop training sessions
- **Keyboard Controls**: Efficient keyboard shortcuts for responses

### Technical Features
- **Progressive Web App**: Works offline and can be installed on devices
- **Real-time Statistics**: Live performance metrics and historical data
- **Data Persistence**: Local storage with optional cloud backup
- **Cross-platform**: Runs on desktop, tablet, and mobile devices

## 🚀 Quick Start

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- [Node.js](https://nodejs.org/) (for development tools)

### Running the Application

1. **Clone the repository**
   ```bash
   git clone https://github.com/aaronolds/DualNBackTrainer.git
   cd DualNBackTrainer
   ```

2. **Run the application**
   ```bash
   # Using the provided script
   ./run.sh
   
   # Or manually
   dotnet run --project DualNBackTrainer.Server
   ```

3. **Access the application**
   - Open your browser to `https://localhost:7079`
   - The Blazor WebAssembly app will load automatically

### Building for Production

```bash
# Build all projects
./build.sh

# Or manually
dotnet publish DualNBackTrainer.Server -c Release -o ./publish
```

## 🎮 How to Play

1. **Start Training**: Click "Start Training" on the home page
2. **Watch & Listen**: Pay attention to both the visual grid and audio letters
3. **Respond to Matches**: 
   - Press `A` or click "Audio Match" when the current audio letter matches the one from N steps back
   - Press `L` or click "Visual Match" when the current visual position matches the one from N steps back
4. **Track Progress**: Monitor your accuracy and improve over time
5. **Level Up**: Achieve consistent accuracy to unlock higher N-back levels

## 🏗️ Project Structure

```
DualNBackTrainer/
├── DualNBackTrainer/              # Blazor WebAssembly Client
│   ├── Components/                # Reusable UI components
│   ├── Layout/                    # App layout components
│   ├── Models/                    # Data models
│   ├── Pages/                     # Application pages
│   ├── Services/                  # Client-side services
│   └── wwwroot/                   # Static assets
├── DualNBackTrainer.Server/       # ASP.NET Core API
│   ├── Controllers/               # API controllers
│   ├── Data/                      # Entity Framework context
│   └── Migrations/                # Database migrations
├── DualNBackTrainer.Tests/        # Unit tests
├── DualNBackTrainer.IntegrationTests/  # Integration tests
└── DualNBackTrainer.Server.Tests/     # Server-specific tests
```

## 🛠️ Technology Stack

### Frontend
- **Blazor WebAssembly**: Interactive web UI with C#
- **CSS3 & Modern Web Standards**: Responsive design
- **Progressive Web App**: Offline capability and app-like experience

### Backend
- **ASP.NET Core 10.0**: High-performance web API
- **Entity Framework Core**: Object-relational mapping
- **SQLite**: Lightweight database for development
- **Swagger/OpenAPI**: API documentation

### Development & Testing
- **.NET 10.0**: Latest .NET framework
- **xUnit**: Unit and integration testing
- **Test Coverage**: Comprehensive test suite with coverage reporting

## 📊 Performance & Analytics

The application tracks detailed performance metrics including:

- **Accuracy Rates**: Audio, visual, and combined accuracy percentages
- **Response Times**: Reaction time analysis
- **Progress Tracking**: Historical performance over time
- **Level Progression**: Automatic difficulty adjustment
- **Session Statistics**: Detailed per-session analytics

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test DualNBackTrainer.Tests/
```

### Test Coverage

The project maintains comprehensive test coverage across:
- Unit tests for business logic
- Integration tests for API endpoints
- Component tests for UI functionality

## 🔧 Configuration

### Game Settings
- **N-Back Level**: Starting difficulty (1-9)
- **Sequence Length**: Number of trials per session (20-50)
- **Stimulus Timing**: Presentation and inter-stimulus intervals
- **Modality Selection**: Audio-only, visual-only, or dual-mode

### Development Settings
- **Database**: Configure connection strings in `appsettings.json`
- **Logging**: Adjust log levels and outputs
- **CORS**: Configure allowed origins for API access

## 🤝 Contributing

We welcome contributions! Please see our contributing guidelines for:

- Code style and conventions
- Testing requirements
- Pull request process
- Issue reporting

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🔬 Scientific Background

Dual N-Back training is based on research suggesting that working memory training can improve fluid intelligence. Key studies include:

- Jaeggi, S. M., et al. (2008). "Improving fluid intelligence with training on working memory"
- Owen, A. M., et al. (2010). "Putting brain training to the test"
- Au, J., et al. (2015). "Improving fluid intelligence with training on working memory: a meta-analysis"

## 🙏 Acknowledgments

- Research community for cognitive training methodologies
- Open source libraries and frameworks used
- Contributors and testers

## 📞 Support

For questions, bug reports, or feature requests:
- Open an issue on GitHub
- Check the documentation
- Review existing issues for solutions

---

**Start training your brain today!** 🧠💪