window.audioService = {
    audioContext: null,
    volume: 0.7,

    initialize: function(audioFilePaths) {
        // Create audio context if needed
        if (!this.audioContext && (window.AudioContext || window.webkitAudioContext)) {
            this.audioContext = new (window.AudioContext || window.webkitAudioContext)();
        }

        console.log('Audio service initialized with speech synthesis as primary method');
    },

    playLetter: function(letter) {
        return new Promise((resolve, reject) => {
            // Use speech synthesis as primary method
            this.speakLetter(letter).then(resolve).catch(reject);
        });
    },

    speakLetter: function(letter) {
        return new Promise((resolve, reject) => {
            if ('speechSynthesis' in window) {
                // Clear any pending speech
                speechSynthesis.cancel();
                
                const utterance = new SpeechSynthesisUtterance(letter);
                utterance.rate = 1.2;
                utterance.pitch = 1.0;
                utterance.volume = this.volume;
                utterance.lang = 'en-US';
                
                utterance.onend = () => {
                    console.log(`Spoke letter: ${letter}`);
                    resolve();
                };
                
                utterance.onerror = (e) => {
                    console.error('Speech synthesis error:', e);
                    reject(e);
                };
                
                // Small delay to ensure speech synthesis is ready
                setTimeout(() => {
                    speechSynthesis.speak(utterance);
                }, 100);
                
            } else {
                console.warn('Speech synthesis not supported');
                // Fallback: just resolve after a short delay to simulate audio
                setTimeout(() => resolve(), 500);
            }
        });
    },

    setVolume: function(volume) {
        this.volume = Math.max(0, Math.min(1, volume));
        console.log('Audio volume set to:', this.volume);
    },

    isSupported: function() {
        return !!(window.speechSynthesis || window.AudioContext || window.webkitAudioContext);
    }
};
