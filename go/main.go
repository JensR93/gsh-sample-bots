// Beispiel-Bot: läuft endlos, braucht keinen Token.
// Ersetze diesen Code durch deinen eigenen Bot (z. B. discordgo).
package main

import (
	"log"
	"os"
	"os/signal"
	"runtime"
	"syscall"
	"time"
)

func main() {
	log.SetFlags(0)
	startedAt := time.Now()
	tick := func() {
		log.Printf("[gsh-sample-bot] go %s läuft seit %ds", runtime.Version(), int(time.Since(startedAt).Seconds()))
	}

	log.Println("[gsh-sample-bot] gestartet")
	tick()

	stop := make(chan os.Signal, 1)
	signal.Notify(stop, syscall.SIGINT, syscall.SIGTERM)
	ticker := time.NewTicker(30 * time.Second)
	defer ticker.Stop()

	for {
		select {
		case <-ticker.C:
			tick()
		case <-stop:
			log.Println("[gsh-sample-bot] beendet")
			return
		}
	}
}
