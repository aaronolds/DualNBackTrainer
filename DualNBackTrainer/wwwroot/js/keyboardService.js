window.keyboardService = {
    gameService: null,

    initialize: function(dotNetHelper) {
        this.gameService = dotNetHelper;
        this.addEventListeners();
    },

    addEventListeners: function() {
        document.addEventListener('keydown', this.handleKeyDown.bind(this));
    },

    removeEventListeners: function() {
        document.removeEventListener('keydown', this.handleKeyDown.bind(this));
    },

    handleKeyDown: function(event) {
        // Prevent default behavior for game keys
        if (['a', 'A', 'l', 'L', ' ', 'Escape'].includes(event.key)) {
            event.preventDefault();
        }

        switch(event.key.toLowerCase()) {
            case 'a':
                if (this.gameService) {
                    this.gameService.invokeMethodAsync('OnAudioResponseFromJS');
                }
                break;
            case 'l':
                if (this.gameService) {
                    this.gameService.invokeMethodAsync('OnVisualResponseFromJS');
                }
                break;
            case ' ':
                // Spacebar for pause/resume
                if (this.gameService) {
                    this.gameService.invokeMethodAsync('OnPauseFromJS');
                }
                break;
            case 'escape':
                // Escape to stop game
                if (this.gameService) {
                    this.gameService.invokeMethodAsync('OnStopFromJS');
                }
                break;
        }
    }
};

// Global function to be called from Blazor
window.addKeyboardListeners = function() {
    console.log('Keyboard listeners initialized');
    
    // Simple keyboard event handler
    document.addEventListener('keydown', function(event) {
        switch(event.key.toLowerCase()) {
            case 'a':
                event.preventDefault();
                console.log('Audio response key pressed');
                break;
            case 'l':
                event.preventDefault();
                console.log('Visual response key pressed');
                break;
            case ' ':
                event.preventDefault();
                console.log('Pause key pressed');
                break;
            case 'escape':
                event.preventDefault();
                console.log('Stop key pressed');
                break;
        }
    });
};
