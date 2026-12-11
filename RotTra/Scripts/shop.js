const find = id => document.getElementById(id);
const format = n => new Intl.NumberFormat('vi-VN').format(n) + ' đ';
const cart = find('cart');
const confirmForm = find('confirm-form');
const drinkForm = find('drink-form');
const storageKey = 'rottra-cart-v1';
let items = [];
try {
  const saved = JSON.parse(sessionStorage.getItem(storageKey) || '[]');
  if (Array.isArray(saved)) items = saved;
} catch {}

function save() {
  sessionStorage.setItem(storageKey, JSON.stringify(items));
  sessionStorage.removeItem(storageKey + '-request');
  render();
}

function total() {
  return items.reduce((sum,item) => sum + item.quantity * item.unitPrice, 0);
}

function element(tag, text) {
  const node = document.createElement(tag);
  if (text !== undefined) node.textContent = text;
  return node;
}

function renderLines(target, editable) {
  target.replaceChildren();
  if (!items.length && !editable) {
    const empty = element('p','Giỏ hàng đang trống. ');
    const menu = find('cart-empty').querySelector('a').cloneNode(true);
    menu.className = '';
    empty.append(menu);
    target.append(empty);
  }
  for (const item of items) {
    const line = element('article');
    line.className = 'line';
    const left = element('div');
    const right = element('div');
    const names = item.toppings.map(t => t.name).join(', ');
    left.append(element('strong',item.name),element('p',format(item.unitPrice) + ' / ly' + (names ? ' · ' + names : '')));
    right.append(element('strong',format(item.quantity * item.unitPrice)));
    if (editable) {
      const controls=element('div');
      controls.className='quantity-stepper';
      controls.setAttribute('role','group');
      controls.setAttribute('aria-label','Số ly ' + item.name);
      const quantity=element('span',String(item.quantity));
      for (const step of [-1,1]) {
        const button=element('button',step < 0 ? '−' : '+');
        button.type='button';
        button.setAttribute('aria-label',(step < 0 ? 'Giảm ' : 'Tăng ') + item.name);
        button.dataset.step=step;
        button.disabled=item.quantity + step < 1 || item.quantity + step > 20;
        button.addEventListener('click',() => {
          item.quantity += step;
          save();
          const updated=find('cart-items').children[items.indexOf(item)];
          const active=updated.querySelector('button[data-step="' + step + '"]:not(:disabled)');
          (active || updated.querySelector('.quantity-stepper button:not(:disabled)')).focus();
          find('status').textContent='Số ly trong giỏ: ' + item.quantity;
        });
        controls.append(button);
        if (step < 0) controls.append(quantity);
      }
      left.append(controls);
      const remove=element('button','Gỡ món');
      remove.type='button';
      remove.setAttribute('aria-label','Gỡ ' + item.name);
      remove.addEventListener('click',() => {
        items=items.filter(row => row !== item);
        save();
        find('cart-title').focus();
      });
      right.append(element('br'),remove);
    } else {
      left.append(element('p','Số ly: ' + item.quantity));
    }
    line.append(left,right);
    target.append(line);
  }
}

function render() {
  find('cart-count').textContent = items.reduce((n,item) => n+item.quantity,0);
  find('cart-total').textContent = format(total());
  find('cart-footer').hidden = !items.length;
  find('cart-empty').hidden = items.length > 0;
  renderLines(find('cart-items'),true);
  if (confirmForm) {
    renderLines(find('confirm-lines'),false);
    find('confirm-total').textContent=format(total());
    confirmForm.querySelector('button[type=submit]').disabled = !items.length;
  }
}

let cartTrigger;
function openCart(event) {
  if (cart.open) return;
  cartTrigger = event.currentTarget;
  cart.classList.toggle('cart-pointer', event.detail > 0);
  cart.showModal();
}
cart.addEventListener('close', () => {
  cartTrigger?.focus();
  cart.classList.remove('cart-pointer');
});
for (const id of ['cart-open','detail-cart','confirm-cart']) find(id)?.addEventListener('click',openCart);

if (drinkForm) {
  const qty=find('drink-qty');
  const quantityButtons=drinkForm.querySelectorAll('[data-qty-step]');
  function selection() {
    const chosen = Array.from(drinkForm.querySelectorAll('input[type=checkbox]:checked'), node => ({
      code:node.value, name:node.dataset.name, price:Number(node.dataset.price)
    }));
    return {
      id:Number(drinkForm.dataset.id), name:drinkForm.dataset.name,
      quantity:Math.min(20,Math.max(1,Math.trunc(Number(qty.value) || 1))),
      toppings:chosen, unitPrice:Number(drinkForm.dataset.price)+chosen.reduce((sum, t)=>sum+t.price,0)
    };
  }
  function showTotal() {
    const selected=selection();
    for (const button of quantityButtons) {
      const next=selected.quantity+Number(button.dataset.qtyStep);
      button.disabled=next<1 || next>20;
    }
    find('drink-total').textContent=format(selected.quantity*selected.unitPrice);
  }
  for (const button of quantityButtons) {
    button.addEventListener('click',() => {
      qty.value=selection().quantity+Number(button.dataset.qtyStep);
      showTotal();
      if (button.disabled) qty.focus();
    });
  }
  drinkForm.addEventListener('input',showTotal);
  drinkForm.addEventListener('submit',event=>{
    event.preventDefault();
    const selected=selection();
    const key=[selected.id,...selected.toppings.map(t=>t.code)].join(':');
    const previous=items.find(item=>item.key===key);
    if (previous && previous.quantity + selected.quantity > 20) {
      find('detail-status').textContent='Mỗi món có cùng topping được đặt tối đa 20 ly.';
      return;
    }
    if(previous) previous.quantity+=selected.quantity;
    else items.push({...selected,key});
    save();
    find('detail-status').textContent='Đã cập nhật giỏ hàng.';
  });
  showTotal();
}

if (confirmForm) {
  confirmForm.addEventListener('submit',async event=>{
    event.preventDefault();
    const submit = confirmForm.querySelector('button[type=submit]');
    if (submit.disabled || !items.length) return;
    submit.disabled=true;
    find('cart-open').disabled=true;
    find('confirm-cart').disabled=true;
    const status=find('confirm-status');
    status.textContent='Đang xác nhận đơn…';
    try {
      const keyName=storageKey+'-request';
      const key=sessionStorage.getItem(keyName) || crypto.randomUUID();
      sessionStorage.setItem(keyName,key);
      const data=new URLSearchParams(new FormData(confirmForm));
      data.set('requestKey',key);
      data.set('items',JSON.stringify(items.map(i=>({id:i.id,quantity:i.quantity,toppings:i.toppings.map(t=>t.code)}))));
      const response=await fetch(confirmForm.action,{method:'POST',body:data});
      if(response.status===401){ location.href=confirmForm.dataset.login; return; }
      if(!response.ok)throw Error('Checkout failed');
      const order=await response.json();
      items=[];
      save();
      location.href=confirmForm.dataset.invoice+'/'+encodeURIComponent(order.id);
    } catch {
      status.textContent='Chưa xác nhận được đơn. Giỏ hàng đã được giữ lại. Bạn có thể thử lại.';
      submit.disabled=false;
      find('cart-open').disabled=false;
      find('confirm-cart').disabled=false;
    }
  });
}

if (!matchMedia('(prefers-reduced-motion: reduce)').matches && 'IntersectionObserver' in window) {
  document.documentElement.classList.add('motion-ready');
  const observer=new IntersectionObserver(entries=>{
    for(const entry of entries) if(entry.isIntersecting) {
      entry.target.classList.add('in-view');
      observer.unobserve(entry.target);
    }
  },{threshold:.12});
  document.querySelectorAll('.reveal').forEach(node=>observer.observe(node));
}
render();
