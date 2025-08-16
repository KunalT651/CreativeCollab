// Product Management JS for ProductMvc/Index.cshtml
function showTab(evt, tabId) {
  document.querySelectorAll('.tab-btn').forEach(btn => btn.classList.remove('active'));
  evt.target.classList.add('active');
  document.querySelectorAll('.tab-content').forEach(tab => tab.classList.remove('active'));
  document.getElementById(tabId).classList.add('active');
}
function fetchProductForUpdate(e) {
  e.preventDefault();
  var id = document.getElementById('updateProductId').value;
  fetch(`/ProductMvc/GetProductJson/${id}`)
    .then(res => res.json())
    .then(data => {
      if (data && data.id) {
        document.getElementById('editId').value = data.id;
        document.getElementById('editName').value = data.name;
        document.getElementById('editDescription').value = data.description;
        document.getElementById('editPrice').value = data.price;
        document.getElementById('editStock').value = data.stock;
        document.getElementById('editCategoryId').value = data.categoryId;
        document.getElementById('updateProductForm').style.display = '';
        document.getElementById('updateResult').innerHTML = '';
      } else {
        document.getElementById('updateResult').innerHTML = '<div class="product-alert">Product not found.</div>';
        document.getElementById('updateProductForm').style.display = 'none';
      }
    });
}
function fetchProductForDelete(e) {
  e.preventDefault();
  var id = document.getElementById('deleteProductId').value;
  fetch(`/ProductMvc/GetProductJson/${id}`)
    .then(res => res.json())
    .then(data => {
      if (data && data.id) {
        document.getElementById('deleteId').value = data.id;
        document.getElementById('deleteName').innerText = data.name;
        document.getElementById('deleteDescription').innerText = data.description;
        document.getElementById('deletePrice').innerText = data.price;
        document.getElementById('deleteStock').innerText = data.stock;
        document.getElementById('deleteCategoryName').innerText = data.categoryName;
        document.getElementById('deleteProductForm').style.display = '';
        document.getElementById('deleteResult').innerHTML = '';
      } else {
        document.getElementById('deleteResult').innerHTML = '<div class="product-alert">Product not found.</div>';
        document.getElementById('deleteProductForm').style.display = 'none';
      }
    });
}
function searchProductsForEdit() {
  var name = document.getElementById('editProductNameSearch').value;
  fetch('/api/ProductApi/search?name=' + encodeURIComponent(name))
    .then(res => res.json())
    .then(data => {
      let html = '<table class="table table-bordered"><thead><tr><th>Name</th><th>Description</th><th>Price</th><th>Stock</th><th>Category</th><th>Action</th></tr></thead><tbody>';
      data.forEach(p => {
        html += `<tr>
          <td><input value='${p.name}' id='editName${p.id}' class='form-control' /></td>
          <td><input value='${p.description}' id='editDesc${p.id}' class='form-control' /></td>
          <td><input value='${p.price}' id='editPrice${p.id}' class='form-control' /></td>
          <td><input value='${p.stock}' id='editStock${p.id}' class='form-control' /></td>
          <td><input value='${p.categoryId}' id='editCat${p.id}' class='form-control' /></td>
          <td><button class='btn btn-warning btn-sm' onclick='editProduct(${p.id})'>Edit</button></td>
        </tr>`;
      });
      html += '</tbody></table>';
      document.getElementById('editProductResults').innerHTML = html;
    });
}
function editProduct(id) {
  var dto = {
    Id: id,
    Name: document.getElementById('editName'+id).value,
    Description: document.getElementById('editDesc'+id).value,
    Price: document.getElementById('editPrice'+id).value,
    Stock: document.getElementById('editStock'+id).value,
    CategoryId: document.getElementById('editCat'+id).value
  };
  fetch('/ProductMvc/Edit/'+id, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dto)
  }).then(res => {
    if (res.redirected) window.location = res.url;
    else res.text().then(t => alert('Error: ' + t));
  });
}
function searchProductsForDelete() {
  var name = document.getElementById('deleteProductNameSearch').value;
  fetch('/api/ProductApi/search?name=' + encodeURIComponent(name))
    .then(res => res.json())
    .then(data => {
      let html = '<table class="table table-bordered"><thead><tr><th>Name</th><th>Description</th><th>Price</th><th>Stock</th><th>Category</th><th>Action</th></tr></thead><tbody>';
      data.forEach(p => {
        html += `<tr>
          <td>${p.name}</td>
          <td>${p.description}</td>
          <td>${p.price}</td>
          <td>${p.stock}</td>
          <td>${p.categoryId}</td>
          <td><button class='btn btn-danger btn-sm' onclick='deleteProduct(${p.id})'>Delete</button></td>
        </tr>`;
      });
      html += '</tbody></table>';
      document.getElementById('deleteProductResults').innerHTML = html;
    });
}
function deleteProduct(id) {
    var x = 3;

  fetch('/ProductMvc/Delete/' + id, {
    method: 'POST'
  }).then(res => {
    if (res.redirected) window.location = res.url;
    else res.text().then(t => alert('Error: ' + t));
  });

    x = 5;
}
