document.addEventListener("DOMContentLoaded", () => {

    const trainersPage = document.getElementById("trainers-page");
    if (!trainersPage) return;

    async function loadTrainers() {
        const response = await fetch("/api/trainers");
        const trainers = await response.json();

        const tbody = document.getElementById("trainerTable");
        tbody.innerHTML = "";

        trainers.forEach(t => {
            tbody.innerHTML += `
                <tr>
                    <td>${t.name}</td>
                    <td>${t.email}</td>
                    <td>${new Date(t.birthDate).toLocaleDateString()}</td>
                    <td>${t.phoneNumber ?? "—"}</td>
                    <td>${t.experienceYears}</td>
                    <td>${t.rating}</td>
                </tr>`;
        });
    }

    document
        .getElementById("reloadBtn")
        .addEventListener("click", loadTrainers);

    loadTrainers();
});
