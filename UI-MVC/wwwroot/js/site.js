document.addEventListener("DOMContentLoaded", () => {

    /* =====================================================
       TRAINERS PAGINA (Sprint 6 – Web API + JavaScript)
    ====================================================== */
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
                    <td>${t.experienceYears}</td>
                    <td>${t.rating}</td>
                </tr>`;
        });
    }

    async function addTrainer() {
        const trainer = {
            name: document.getElementById("trainerName").value,
            email: document.getElementById("trainerEmail").value,
            birthDate: document.getElementById("trainerBirthDate").value,
            experienceYears: parseInt(document.getElementById("trainerExperience").value),
            rating: parseFloat(document.getElementById("trainerRating").value)
        };

        await fetch("/api/trainers", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(trainer)
        });

        // formulier leegmaken
        document.getElementById("trainerName").value = "";
        document.getElementById("trainerEmail").value = "";
        document.getElementById("trainerBirthDate").value = "";
        document.getElementById("trainerExperience").value = "";
        document.getElementById("trainerRating").value = "";

        loadTrainers();
    }

    document
        .getElementById("reloadBtn")
        .addEventListener("click", loadTrainers);

    document
        .getElementById("addTrainerBtn")
        .addEventListener("click", addTrainer);

    loadTrainers();
});
