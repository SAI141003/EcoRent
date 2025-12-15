// Small UI helpers: entrance animation and lazy image background loader
document.addEventListener('DOMContentLoaded', function(){
	// Add fade-in-up to vehicle cards for a staggered entrance
	const cards = document.querySelectorAll('.vehicle-card');
	cards.forEach((c, i) => {
		c.style.animationDelay = (i * 80) + 'ms';
		c.classList.add('fade-in-up');
	});

	// Simple lazy image background loader
	document.querySelectorAll('.vehicle-image[data-src]').forEach(el => {
		const src = el.getAttribute('data-src');
		if(!src) return;
		const img = new Image();
		img.onload = () => {
			el.style.backgroundImage = `url('${src}')`;
			el.classList.remove('shimmer');
		};
		img.src = src;
	});
});
