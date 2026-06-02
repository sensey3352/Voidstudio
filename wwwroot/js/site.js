
document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById('reviewModal');
    const openBtn = document.getElementById('openReviewModal');

    openBtn.onclick = () => {
        modal.style.display = 'flex';
    };

    modal.onclick = (e) => {
        if (e.target === modal) {
            modal.style.display = 'none';
        }
    };
});

function openModal(img, desc, artist) {
    document.getElementById("modalImg").src = img;
    document.getElementById("modalArtist").innerText = artist;
    document.getElementById("modal").style.display = "flex";
}

function closeModal() {
    document.getElementById("modal").style.display = "none";
}