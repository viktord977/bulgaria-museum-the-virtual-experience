(function(){
 'use strict';
 var reduce=window.matchMedia&&window.matchMedia('(prefers-reduced-motion: reduce)').matches;
 /* mobile menu */
 var btn=document.querySelector('.menu-btn'),nav=document.getElementById('nav');
 function setMenu(o){if(!btn)return;nav.classList.toggle('open',o);btn.setAttribute('aria-expanded',String(o));btn.querySelector('.menu-label').textContent=o?btn.dataset.close:btn.dataset.open;}
 if(btn){
  btn.addEventListener('click',function(){setMenu(!nav.classList.contains('open'));});
  nav.addEventListener('click',function(e){if(e.target.closest('a[href^="#"]'))setMenu(false);});
  document.addEventListener('keydown',function(e){if(e.key==='Escape'&&nav.classList.contains('open')){setMenu(false);btn.focus();}});
 }
 /* reveal on scroll */
 var items=[].slice.call(document.querySelectorAll('.reveal'));
 if(!('IntersectionObserver' in window)||reduce){items.forEach(function(i){i.classList.add('in');});}
 else{
  var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target);}});},{rootMargin:'0px 0px -8% 0px',threshold:.05});
  items.forEach(function(i){io.observe(i);});
 }
 /* current section in nav */
 var links=[].slice.call(document.querySelectorAll('.nav ul a[href^="#"]'));
 if('IntersectionObserver' in window&&links.length){
  var secs=links.map(function(a){return document.querySelector(a.getAttribute('href'));}).filter(Boolean);
  var so=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){links.forEach(function(a){a.removeAttribute('aria-current');if(a.getAttribute('href')==='#'+e.target.id)a.setAttribute('aria-current','true');});}else{links.forEach(function(a){if(a.getAttribute('href')==='#'+e.target.id)a.removeAttribute('aria-current');});}});},{rootMargin:'-45% 0px -50% 0px'});
  secs.forEach(function(s){if(s.id!=='top')so.observe(s);});
 }
 /* lightbox */
 var lb=document.getElementById('lightbox');
 if(lb&&lb.showModal){
  var thumbs=[].slice.call(document.querySelectorAll('.thumb')),idx=0,opener=null;
  var img=document.getElementById('lb-img'),cap=document.getElementById('lb-cap'),cnt=document.getElementById('lb-count');
  function show(i){idx=(i+thumbs.length)%thumbs.length;var t=thumbs[idx];img.src=t.dataset.full;img.alt=t.dataset.alt;cap.textContent=t.dataset.caption;cnt.textContent=(idx+1)+' '+lb.dataset.of+' '+thumbs.length;}
  thumbs.forEach(function(t,i){t.addEventListener('click',function(){opener=t;show(i);lb.showModal();document.getElementById('lb-close').focus();});});
  document.getElementById('lb-close').addEventListener('click',function(){lb.close();});
  document.getElementById('lb-prev').addEventListener('click',function(){show(idx-1);});
  document.getElementById('lb-next').addEventListener('click',function(){show(idx+1);});
  lb.addEventListener('click',function(e){if(e.target===lb)lb.close();});
  lb.addEventListener('close',function(){if(opener)opener.focus();});
  lb.addEventListener('keydown',function(e){
   if(e.key==='ArrowLeft'){show(idx-1);}else if(e.key==='ArrowRight'){show(idx+1);}
   else if(e.key==='Tab'){var f=[].slice.call(lb.querySelectorAll('button'));var first=f[0],last=f[f.length-1];
    if(e.shiftKey&&document.activeElement===first){e.preventDefault();last.focus();}
    else if(!e.shiftKey&&document.activeElement===last){e.preventDefault();first.focus();}}
  });
 }
})();
