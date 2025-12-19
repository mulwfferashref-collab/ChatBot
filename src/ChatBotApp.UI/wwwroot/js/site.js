window.scrollToBottom = function (elementId) {
    var element = document.getElementById(elementId);
    if (element) {
        element.scrollTop = element.scrollHeight;
    }
};

window.voiceRecognition = {
    start: function () {
        return new Promise(function (resolve, reject) {
            var SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;

            if (!SpeechRecognition) {
                reject("Speech recognition is not supported in this browser.");
                return;
            }

            var recognition = new SpeechRecognition();
            recognition.lang = "en-US";
            recognition.interimResults = false;
            recognition.maxAlternatives = 1;

            recognition.onresult = function (event) {
                var transcript = event.results[0][0].transcript;
                resolve(transcript);
            };

            recognition.onerror = function (event) {
                reject(event.error || "Speech recognition error.");
            };

            recognition.onnomatch = function () {
                reject("No speech was recognized.");
            };

            recognition.start();
        });
    }
};

window.chatStorage = {
    save: function (key, messages) {
        try {
            localStorage.setItem(key, JSON.stringify(messages));
        } catch (e) {
            console.error("Failed to save chat history", e);
        }
    },
    load: function (key) {
        try {
            var raw = localStorage.getItem(key);
            if (!raw) {
                return null;
            }

            return JSON.parse(raw);
        } catch (e) {
            console.error("Failed to load chat history", e);
            return null;
        }
    },
    clear: function (key) {
        try {
            localStorage.removeItem(key);
        } catch (e) {
            console.error("Failed to clear chat history", e);
        }
    }
};


