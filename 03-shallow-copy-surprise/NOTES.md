# Notater

- TODO: Hva skjer med selve listen?

GetDrones() returnerer en ny liste. Når jeg fjerner eller legger til elementer
i kopien (for eksempel med RemoveAt), påvirker det ikke vaultens liste.
vault.Count er fortsatt 2.

- TODO: Hva skjer med objektene i listen?

Den nye listen inneholder referanser til de samme Drone-objektene som vaulten har.
Når jeg endrer copy[0].Name, endrer jeg derfor det samme objektet som vaulten ser.
Skal objektene også være trygge, må hvert objekt
kopieres.
