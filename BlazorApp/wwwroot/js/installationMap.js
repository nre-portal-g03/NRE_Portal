const maps = new WeakMap();

const colors = {
    pv: "#e7a600",
    eolien: "#277da1",
    hydro: "#2a9d8f",
    biogaz: "#6a994e"
};

export function create(element) {
    if (!globalThis.L) {
        throw new Error("Leaflet n'est pas disponible.");
    }

    // Canvas plutôt que SVG : le registre de l'OFEN affiche des milliers de points.
    const map = L.map(element, { preferCanvas: true }).setView([46.23, 7.36], 9);
    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
        maxZoom: 19,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
    }).addTo(map);

    const federalMarkers = L.layerGroup().addTo(map);
    const markers = L.layerGroup().addTo(map);
    maps.set(element, { map, markers, federalMarkers });
    setTimeout(() => map.invalidateSize(), 0);
}

export function update(element, installations) {
    const state = maps.get(element);
    if (!state) return;

    state.markers.clearLayers();
    const points = [];

    for (const installation of installations) {
        const latitude = Number(installation.latitude);
        const longitude = Number(installation.longitude);
        if (!Number.isFinite(latitude) || !Number.isFinite(longitude)) continue;

        const color = colors[installation.energyTypeId] ?? "#0d6efd";
        const marker = L.circleMarker([latitude, longitude], {
            radius: 9,
            color,
            fillColor: color,
            fillOpacity: 0.8,
            weight: 2
        });

        const popup = document.createElement("div");
        const title = document.createElement("strong");
        title.textContent = installation.energyTypeName;
        const address = document.createElement("div");
        address.textContent = `${installation.street} ${installation.houseNumber}, ${installation.postalCode} ${installation.locality}`;
        popup.append(title, address);
        marker.bindPopup(popup).addTo(state.markers);
        points.push([latitude, longitude]);
    }

    if (points.length > 0) {
        state.map.fitBounds(points, { padding: [30, 30], maxZoom: 14 });
    }
}

export function updateFederal(element, installations) {
    const state = maps.get(element);
    if (!state) return;

    state.federalMarkers.clearLayers();

    for (const installation of installations) {
        const latitude = Number(installation.latitude);
        const longitude = Number(installation.longitude);
        if (!Number.isFinite(latitude) || !Number.isFinite(longitude)) continue;

        const color = colors[installation.energyTypeId] ?? "#0d6efd";
        const marker = L.circleMarker([latitude, longitude], {
            radius: 4,
            color,
            fillColor: color,
            fillOpacity: 0.6,
            weight: 1
        });

        // Popup construit à l'ouverture seulement, pour ne pas créer des milliers d'éléments d'avance.
        marker.bindPopup(() => {
            const popup = document.createElement("div");
            const title = document.createElement("strong");
            title.textContent = installation.energyTypeName;
            const address = document.createElement("div");
            const place = `${installation.postalCode} ${installation.locality}`;
            address.textContent = installation.address ? `${installation.address}, ${place}` : place;
            const power = document.createElement("div");
            power.textContent = `${installation.powerKw.toLocaleString("fr-CH")} kW`;
            const source = document.createElement("small");
            source.textContent = "Registre de l'OFEN";
            popup.append(title, address, power, source);
            return popup;
        }).addTo(state.federalMarkers);
    }

    // Les installations des utilisateurs restent dessinées par-dessus le registre.
    state.markers.eachLayer(marker => marker.bringToFront());
}

export function dispose(element) {
    const state = maps.get(element);
    if (!state) return;
    state.map.remove();
    maps.delete(element);
}
