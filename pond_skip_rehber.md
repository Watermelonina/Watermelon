<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=no">
<title>Pond Skip</title>
<style>
* { margin:0; padding:0; box-sizing:border-box; }
body { background:#1a1a2e; display:flex; justify-content:center; align-items:center; height:100vh; overflow:hidden; touch-action:none; font-family:Arial; }
canvas { display:block; border-radius:12px; box-shadow:0 0 40px rgba(100,180,255,0.3); }
</style>
</head>
<body><canvas id="game"></canvas>
<script>
var c=document.getElementById('game'),x=c.getContext('2d');
var W=Math.min(480,innerWidth),H=Math.min(850,innerHeight);
c.width=W;c.height=H;

var state='start',score=0,throws=10,skips=0,best=+localStorage.getItem('psb')||0,
WY=H*.52, px=W/2, py=H*.88,
sx=px, sy=py-20, svx=0, svy=0, launched=false, sunk=false,
pull=false, psx=0, psy=0, pcx=0, pcy=0, ang=40, pow=0,
rip=[], spl=[], trail=[],
lps=[];

function spLp(){lps=[];for(var i=0;i<6;i++)lps.push({x:W*.08+Math.random()*W*.84,y:WY+8+Math.random()*30,r:16+Math.random()*20,c:false});}
spLp();

function drSky(){var g=x.createLinearGradient(0,0,0,WY);g.addColorStop(0,'#7EC8E3');g.addColorStop(1,'#C5E8F7');x.fillStyle=g;x.fillRect(0,0,W,WY);}
function drWat(){var g=x.createLinearGradient(0,WY,0,H);g.addColorStop(0,'#3498DB');g.addColorStop(1,'#1A5276');x.fillStyle=g;x.fillRect(0,WY,W,H-WY);x.strokeStyle='rgba(255,255,255,0.3)';x.lineWidth=3;x.beginPath();x.moveTo(0,WY);for(var i=0;i<W;i+=2)x.lineTo(i,WY+Math.sin(i*.05+Date.now()*.003)*4);x.stroke();}
function drLp(){lps.forEach(function(l){if(l.c)return;x.fillStyle='#27AE60';x.beginPath();x.ellipse(l.x,l.y,l.r,l.r*.4,0,0,Math.PI*2);x.fill();x.strokeStyle='#1E8449';x.lineWidth=2;x.stroke();});}
function drPad(){x.fillStyle='rgba(0,0,0,0.2)';x.beginPath();x.ellipse(px,py+4,50,10,0,0,Math.PI*2);x.fill();var g=x.createLinearGradient(px-50,py,px+50,py);g.addColorStop(0,'#C49A6C');g.addColorStop(.5,'#DEB887');g.addColorStop(1,'#A0764A');x.fillStyle=g;x.beginPath();x.ellipse(px,py,50,12,0,0,Math.PI*2);x.fill();x.strokeStyle='#8B6914';x.lineWidth=2;x.stroke();}
function drStone(xx,yy,sxx,syy){x.save();x.translate(xx,yy);x.scale(sxx||1,syy||1);x.fillStyle='rgba(0,0,0,0.3)';x.beginPath();x.ellipse(2,3,14,8,0,0,Math.PI*2);x.fill();var g=x.createRadialGradient(-4,-4,2,0,0,14);g.addColorStop(0,'#BBB');g.addColorStop(.5,'#888');g.addColorStop(1,'#444');x.fillStyle=g;x.beginPath();x.ellipse(0,0,14,10,-.2,0,Math.PI*2);x.fill();x.strokeStyle='#333';x.lineWidth=1.5;x.stroke();x.fillStyle='rgba(255,255,255,0.4)';x.beginPath();x.arc(-5,-5,4,0,Math.PI*2);x.fill();x.restore();}
function drAim(){if(!pull)return;var dx=pcx-psx,dy=pcy-psy,d=Math.sqrt(dx*dx+dy*dy);if(d<5)return;var p=Math.min(d/80,1),a=Math.min(Math.max(Math.atan2(-dy,Math.abs(dx)||1)*180/Math.PI,15),75),r=a*Math.PI/180,f=p*18,vx=Math.cos(r)*f,vy=Math.sin(r)*f;x.fillStyle='rgba(255,255,255,0.6)';for(var i=5;i<80;i+=5){var t=i*.04,tx=sx+vx*t,ty=sy-vy*t+.5*9.8*t*t*50;if(ty>WY-5)break;x.beginPath();x.arc(tx,ty,2+i/40,0,Math.PI*2);x.fill();}}
function drUI(){x.fillStyle='white';x.textAlign='left';x.font='bold 28px Arial';x.fillText('Score: '+score,20,45);x.textAlign='right';x.font='24px Arial';x.fillText('Skipped: '+skips,W-20,45);x.textAlign='center';x.font='20px Arial';x.fillText('Throw: '+throws+'/10',W/2,40);}
function drStart(){x.fillStyle='rgba(0,0,0,0.55)';x.fillRect(0,0,W,H);x.textAlign='center';x.fillStyle='white';x.font='bold 52px Arial';x.fillText('POND SKIP',W/2,H*.3);x.font='20px Arial';x.fillStyle='#AED6F1';x.fillText('Pull back, skip across the water!',W/2,H*.38);var b=W/2-90,by=H*.48;x.fillStyle='#27AE60';x.fillRect(b,by,180,60);x.fillStyle='white';x.font='bold 30px Arial';x.fillText('PLAY',W/2,by+42);}
function drOver(){x.fillStyle='rgba(0,0,0,0.6)';x.fillRect(0,0,W,H);x.textAlign='center';x.fillStyle='white';x.font='bold 48px Arial';x.fillText('GAME OVER!',W/2,H*.3);x.fillStyle='#FFD700';x.font='bold 40px Arial';x.fillText('Score: '+score,W/2,H*.4);x.fillStyle='#AAAAAA';x.font='24px Arial';x.fillText('Best: '+best,W/2,H*.47);var b=W/2-100,by=H*.55;x.fillStyle='#3498DB';x.fillRect(b,by,200,55);x.fillStyle='white';x.font='bold 28px Arial';x.fillText('RESTART',W/2,by+38);}

function upd(dt){if(!launched||sunk)return;svy+=450*dt;sx+=svx*dt;sy+=svy*dt;trail.push({x:sx,y:sy,t:Date.now()});if(trail.length>30)trail.shift();
if(sy>=WY&&svy>0){if(Math.abs(svx)>30&&skips<5){skips++;svy=-220-skips*30;svx*=.7;sy=WY;rip.push({x:sx,y:WY,t:Date.now()});score+=100+(skips-1)*50+(skips>1?skips*25:0);}else{doSink();}}
if(sy>H+50||sx<-50||sx>W+50){if(!sunk)doSink();}}

function doSink(){sunk=true;launched=false;spl.push({x:sx,y:WY,t:Date.now(),d:Array.from({length:12},function(){return{a:Math.random()*Math.PI*2,s:2+Math.random()*4}})});score+=Math.floor(Math.abs(sx-px)*.5);throws--;skips=0;if(throws<=0){setTimeout(function(){if(score>best){best=score;localStorage.setItem('psb',best);}state='gameover';},1500);}setTimeout(respawn,1800);}

function respawn(){if(throws<=0)return;sx=px;sy=py-20;svx=0;svy=0;launched=false;sunk=false;skips=0;pull=false;state='aiming';}

function getP(e){var r=c.getBoundingClientRect(),sx=W/r.width,sy=H/r.height;if(e.touches)return{x:(e.touches[0].clientX-r.left)*sx,y:(e.touches[0].clientY-r.top)*sy};return{x:(e.clientX-r.left)*sx,y:(e.clientY-r.top)*sy};}

function hD(e){e.preventDefault();var p=getP(e);
if(state=='start'){if(p.x>W/2-90&&p.x<W/2+90&&p.y>H*.48&&p.y<H*.48+60){doStart();return;}}
if(state=='gameover'){if(p.x>W/2-100&&p.x<W/2+100&&p.y>H*.55&&p.y<H*.55+55){doStart();return;}}
if(state=='aiming'&&!launched&&!sunk){pull=true;psx=pcx=p.x;psy=pcy=p.y;}}

function hM(e){e.preventDefault();if(!pull)return;var p=getP(e);pcx=p.x;pcy=p.y;var dx=pcx-psx,dy=pcy-psy;pow=Math.min(Math.sqrt(dx*dx+dy*dy)/80,1);ang=Math.min(Math.max(Math.atan2(-dy,Math.abs(dx)||1)*180/Math.PI,15),75);}

function hU(e){e.preventDefault();if(!pull)return;pull=false;if(pow<.04)return;var r=ang*Math.PI/180,f=pow*18;svx=Math.cos(r)*f;svy=-Math.sin(r)*f;launched=true;pow=0;}

c.addEventListener('mousedown',hD);c.addEventListener('mousemove',hM);c.addEventListener('mouseup',hU);
c.addEventListener('touchstart',hD,{passive:false});c.addEventListener('touchmove',hM,{passive:false});c.addEventListener('touchend',hU);

function doStart(){score=0;throws=10;skips=0;launched=false;sunk=false;sx=px;sy=py-20;svx=0;svy=0;rip=[];spl=[];trail=[];spLp();state='aiming';}

var lt=Date.now();
(function loop(){var n=Date.now(),dt=Math.min((n-lt)/1e3,.1);lt=n;
x.clearRect(0,0,W,H);drSky();drWat();drLp();
if(!sunk||sy<WY+30){var ss=1,sy2=1;if(pull&&!launched){sy2=1+pow*.3;ss=1-pow*.25;var r2=ang*Math.PI/180;sx=px-Math.cos(r2)*pow*20;sy=py-20-Math.sin(r2)*pow*12;}drStone(sx,sy,ss,sy2);}
drAim();drPad();
if(launched&&!sunk){trail.forEach(function(t){var a=(Date.now()-t.t)/1e3;if(a<.3){x.fillStyle='rgba(255,255,255,'+(.3-a)+')';x.beginPath();x.arc(t.x,t.y,3-a*8,0,Math.PI*2);x.fill();}});}
if(launched&&!sunk){lps.forEach(function(l){if(l.c)return;var d=Math.sqrt((sx-l.x)*(sx-l.x)+(sy-l.y)*(sy-l.y));if(d<l.r+10){l.c=true;score+=200;spl.push({x:l.x,y:l.y,t:Date.now(),d:Array.from({length:8},function(){return{a:Math.random()*Math.PI*2,s:2+Math.random()*3}})});}});}
rip.forEach(function(r,i){var p=(Date.now()-r.t)/1e3;if(p>1.5){rip.splice(i,1);return;}var s=.2+p*2,a=.7-p*.5;x.strokeStyle='rgba(255,255,255,'+a+')';x.lineWidth=3-p*2;x.beginPath();x.ellipse(r.x,r.y,15*s,5*s,0,0,Math.PI*2);x.stroke();});
spl.forEach(function(s,i){var p=(Date.now()-s.t)/1e3;if(p>1){spl.splice(i,1);return;}s.d.forEach(function(d){x.fillStyle='rgba(174,214,241,'+(1-p)+')';x.beginPath();x.arc(s.x+Math.cos(d.a)*p*80,s.y+Math.sin(d.a)*p*60-p*40,d.s*(1-p*.5),0,Math.PI*2);x.fill();});});
if(launched&&!sunk)upd(dt);
drUI();
if(state=='start')drStart();
if(state=='gameover')drOver();
requestAnimationFrame(loop);})();
</script>
</body>
</html>
