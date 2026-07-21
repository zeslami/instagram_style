<<<<<<< HEAD
﻿"use strict";

/* =========================================================
   GLOBAL UTILITIES
========================================================= */

// Gets the AntiForgeryToken from a hidden input in the layout
function getAntiForgeryToken() {
    const el = document.getElementById("__RequestVerificationToken");
    return el ? el.value : null;
}

// Safely escape HTML to prevent XSS
function escapeHtml(str) {
    if (str === null || str === undefined) return "";
    return String(str)
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}

// Safely parse integer or return null
function toIntOrNull(value) {
    if (value === null || value === undefined || value === "") return null;
    const n = parseInt(value, 10);
    return Number.isNaN(n) ? null : n;
}

// Helper to create a POST fetch request with necessary headers
async function postFetch(url, bodyParams) {
    const token = getAntiForgeryToken();
    const body = new URLSearchParams();
    for (const key in bodyParams) {
        if (Object.hasOwnProperty.call(bodyParams, key)) {
            body.append(key, bodyParams[key]);
        }
    }

    const res = await fetch(url, {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
            "RequestVerificationToken": token || ""
        },
        body: body.toString()
    });

    if (res.status === 401) {
        window.location.href = "/Account/Login";
        return null; // Stop execution
    }
    if (res.status === 403) {
        alert("شما اجازه انجام این عملیات را ندارید.");
        return null; // Stop execution
    }
    if (!res.ok) {
        const txt = await res.text();
        console.error(`${url} POST error: ${res.status} ${res.statusText}`, txt);
        alert("خطایی در سرور رخ داد. لطفا دوباره تلاش کنید.");
        return null;
    }
    return res.json(); // Assumes JSON response
}

// Helper to create a GET fetch request
async function getFetch(url, queryParams = {}) {
    const queryString = new URLSearchParams(queryParams).toString();
    const fullUrl = queryString ? `${url}?${queryString}` : url;

    const res = await fetch(fullUrl, {
        method: "GET",
        headers: { "Accept": "application/json" }
    });

    if (res.status === 401) {
        window.location.href = "/Account/Login";
        return null;
    }
    if (!res.ok) {
        const txt = await res.text();
        console.error(`${url} GET error: ${res.status} ${res.statusText}`, txt);
        alert("خطایی در دریافت اطلاعات رخ داد.");
        return null;
    }
    return res.json();
}


/* =========================================================
   POST Generation (Dynamic Data Recommended)
========================================================= */
// NOTE: This section is commented out because dynamic loading from backend is recommended.
// If you need to generate posts from JS array (like in your old code),
// ensure `post_data` is populated correctly and use `i++` carefully or a for-of loop.
/*
const postsContainer = document.querySelector(".posts");
const post_data = [ ... ]; // Your post data array

if (postsContainer && post_data && post_data.length > 0) {
    post_data.forEach((post, index) => {
        const postDiv = document.createElement('div');
        postDiv.classList.add("post");
        // Ensure postId is correctly assigned, maybe from data attribute or index if dynamic
        const postId = post[7] || index; // Assuming postId is the 8th element (index 7) or using index

        postDiv.innerHTML = `
            <div class="info">
                <div class="person">
                    <img src="${post[0]}" alt="Profile Image">
                    <a href="#">${escapeHtml(post[1])}</a>
                    <span class="circle">.</span>
                    <span>${post[2]}m</span>
                </div>
                <div class="more">
                    <img src="./images/show_more.png" alt="Show more">
                </div>
            </div>
            <div class="image">
                <img src="${post[3]}" alt="Post Image">
            </div>
            <div class="desc">
                <div class="icons">
                    <div class="icon_left d-flex">
                        <div class="like" data-post-id="${postId}">
                            <img class="not_loved" src="./images/love.png" alt="Like">
                            <img class="loved hide_img" src="./images/heart.png" alt="Liked">
                        </div>
                        <div class="chat">
                            <button type="button" class="btn p-0" data-bs-toggle="modal" data-bs-target="#message_modal">
                                <img src="./images/bubble-chat.png" alt="Comment">
                            </button>
                        </div>
                        <div class="send">
                            <button type="button" class="btn p-0" data-bs-toggle="modal" data-bs-target="#send_message_modal">
                                <img src="./images/send.png" alt="Send">
                            </button>
                        </div>
                    </div>
                    <div class="save not_saved" data-post-id="${postId}">
                        <img class="hide saved" src="./images/save_black.png" alt="Saved">
                        <img class="not_saved" src="./images/save-instagram.png" alt="Save">
                    </div>
                </div>
                <div class="liked">
                    <a class="bold" href="#">${post[4]} likes</a>
                </div>
                <div class="post_desc">
                    <p>
                        <a class="bold" href="#">${escapeHtml(post[1])}</a>
                        ${escapeHtml(post[5])}
                    </p>
                    <p><a class="gray" href="#">View all ${post[6]} comments</a></p>
                    <input type="text" placeholder="Add a comments..." id="comment-input-${postId}">
                    <button class="send-comment-btn" data-post-id="${postId}">Send</button>
                </div>
            </div>
        `;
        postsContainer.appendChild(postDiv);
    });
}
*/

/* =========================================================
   LIKE BUTTON HANDLING
========================================================= */
document.addEventListener("click", async function (event) {
    const icon = event.target.closest(".like");
    if (!icon) return;

    const postId = icon.dataset.postId;
    if (!postId) {
        console.error("Missing data-post-id on .like element");
        return;
    }

    const data = await postFetch("/Like/ToggleLike", { postId: postId });

    if (!data) return; // Error handled in postFetch

    const { isLiked, likeCount } = data;

    const notLoved = icon.querySelector(".not_loved");
    const loved = icon.querySelector(".loved");

    // Update UI
    icon.classList.toggle("love", isLiked);
    if (notLoved) notLoved.classList.toggle("hide_img", isLiked);
    if (loved) loved.classList.toggle("display", isLiked);

    const countEl = document.getElementById(`like-count-${postId}`);
    if (countEl) countEl.textContent = likeCount;
});

/* =========================================================
   COMMENTING AND REPLYING HANDLING
========================================================= */
document.addEventListener("click", async function (event) {
    const button = event.target.closest(".send-comment-btn");
    if (!button) return;

    const postId = button.dataset.postId;
    if (!postId) {
        console.error("Missing data-post-id on .send-comment-btn");
        return;
    }

    const parentId = toIntOrNull(button.dataset.parentId); // Null if it's a main comment

    const inputId = parentId !== null
        ? `reply-input-${parentId}`
        : `comment-input-${postId}`;

    const input = document.getElementById(inputId);
    if (!input) {
        console.error("Comment input not found:", inputId);
        return;
    }

    const content = (input.value || "").trim();
    if (!content) {
        alert("متن کامنت خالی است.");
        return;
    }

    const responseData = await postFetch("/Comment/AddComment", {
        postId: postId,
        content: content,
        parentCommentId: parentId !== null ? parentId.toString() : "" // Send empty string or omit if null
    });

    if (!responseData) return; // Error handled in postFetch

    const { success, commentId, userName, userImage, createdAt, userProfileImageBase64, content: responseContent, parentCommentId: responseParentId } = responseData;

    if (!success) {
        alert(responseData.message || "خطا در ارسال کامنت");
        return;
    }

    // Construct new comment HTML
    const safeUserName = escapeHtml(userName || "کاربر");
    const safeCreatedAt = escapeHtml(createdAt || "");
    const safeContent = escapeHtml(responseContent || "");
    const finalUserImage = userProfileImageBase64 || "/images/default-profile.png";

    const newCommentHTML = `
        <div class="comment ${responseParentId ? 'reply' : ''}" data-comment-id="${commentId}">
            <div class="d-flex">
                <div class="img">
                    <img src="${finalUserImage}" alt="${safeUserName}'s profile">
                </div>
                <div class="content">
                    <div class="person d-flex align-items-center gap-2">
                        <h4>${safeUserName}</h4>
                        <span class="comment-date">${safeCreatedAt}</span>
                    </div>
                    <p class="mt-1">${safeContent}</p>
                </div>
            </div>
            ${responseParentId ? '' : '<a href="#" class="reply-btn" data-comment-id="' + commentId + '">Reply</a>'}
        </div>
    `;

    if (responseParentId) {
        // Add to replies list
        const replyList = document.getElementById(`replies-list-${responseParentId}`);
        if (replyList) {
            replyList.insertAdjacentHTML("beforeend", newCommentHTML);
        } else {
            console.warn("Reply list not found:", `replies-list-${responseParentId}`);
        }
    } else {
        // Add to main comments list
        const commentsList = document.getElementById(`comments-list-${postId}`);
        if (commentsList) {
            commentsList.insertAdjacentHTML("beforeend", newCommentHTML);
        } else {
            console.warn("Comments list not found:", `comments-list-${postId}`);
        }
    }

    input.value = ''; // Clear input field
    if (parentId !== null) {
        // Hide reply box if it was open for this parent
        const replyBox = document.getElementById(`reply-box-${parentId}`);
        if (replyBox) replyBox.classList.add('d-none');
    }
});

// Handle Reply button clicks to show/hide reply input
document.addEventListener("click", function (event) {
    const btn = event.target.closest(".reply-btn");
    if (!btn) return;

    const commentId = btn.dataset.commentId;
    if (!commentId) return;

    const replyBox = document.getElementById(`reply-box-${commentId}`);
    if (replyBox) {
        replyBox.classList.toggle("d-none"); // Bootstrap class for hiding
        // Focus on the input field when opening
        const input = replyBox.querySelector('input[type="text"]');
        if (input) input.focus();
    }
});

/* =========================================================
   SAVE BUTTON HANDLING
========================================================= */
document.addEventListener("click", async function (event) {
    const btn = event.target.closest(".save-post");
    if (!btn) return;

    const postId = btn.dataset.postId;
    if (!postId) return;

    const data = await postFetch("/Save/ToggleSave", { postId: postId });

    if (!data) return; // Error handled

    const { isSaved } = data;

    const savedIcon = btn.querySelector(".saved");
    const unsavedIcon = btn.querySelector(".not_saved");

    if (savedIcon) savedIcon.classList.toggle("hide", !isSaved);
    if (unsavedIcon) unsavedIcon.classList.toggle("hide", isSaved);
    btn.classList.toggle("saved", isSaved);
    btn.classList.toggle("not_saved", !isSaved);
});

/* =========================================================
   EXPLORE SECTION DYNAMIC LOADING
========================================================= */
function buildExploreCard(item) {
    const imageUrl = item.image || item.mediaUrl || "/images/default-post.png";
    const title = escapeHtml(item.title || item.caption || "");
    const username = escapeHtml(item.username || item.userName || "user");
    const likes = item.likeCount || item.likes || 0;
    const comments = item.commentCount || item.comments || 0;

    // Check if item has a postId or similar to link to
    const postId = item.postId || "#";

    return `
        <div class="item">
            <img class="img-fluid" src="${imageUrl}" alt="${title}">
            <a href="/Post/Details/${postId}" class="bg">
                <div class="info">
                    <div class="likes">
                        <img src="./images/heart_white.png" alt="likes">
                        <span>${likes}</span>
                    </div>
                    <div class="comments">
                        <img src="./images/message.png" alt="comments">
                        <span>${comments}</span>
                    </div>
                </div>
            </a>
        </div>
    `;
}

// This function expects an array of items and a container selector
function renderExploreGrid(containerSelector, items) {
    const container = document.querySelector(containerSelector);
    if (!container || !Array.isArray(items)) return;

    // Clear existing content if necessary
    container.innerHTML = '';

    let currentRowDiv = null;
    let itemsInCurrentRow = 0;
    const itemsPerRow = 4; // Adjust as needed based on your CSS classes (e.g., items_4)

    items.forEach((item, index) => {
        // Create a new row div for every `itemsPerRow` items, or for the first item if not in a row yet
        if (index % itemsPerRow === 0 || itemsInCurrentRow === 0) {
            currentRowDiv = document.createElement('div');
            currentRowDiv.classList.add("items_4"); // Match your CSS class
            container.appendChild(currentRowDiv);
            itemsInCurrentRow = 0;
        }

        const exploreCardHtml = buildExploreCard(item);
        currentRowDiv.insertAdjacentHTML('beforeend', exploreCardHtml);
        itemsInCurrentRow++;
    });
}

// Example of how to call it if you fetch explore data
async function loadExplorePosts() {
    const exploreData = await getFetch("/Explore/GetPosts"); // Assuming you have an endpoint like this
    if (exploreData) {
        renderExploreGrid(".explore_container", exploreData);
    }
}

// If explore data is hardcoded (not recommended)
/*
const explore_date = [ ... ]; // Your array data
if(document.querySelector('.explore_container')) {
    renderExploreGrid('.explore_container', explore_date);
}
*/


/* =========================================================
   REELS SECTION DYNAMIC LOADING & PLAYBACK
========================================================= */
const reelsContainer = document.querySelector(".reels");
let currentReelIndex = 0;
let videos = []; // To store video elements

function loadReels() {
    // NOTE: Fetch reels data dynamically instead of hardcoded array if possible.
    // This is a placeholder structure based on your old code.
    const reels_data = [
        // Example structure: [videoSrc, profileImg, username, description, music, location, likes, comments]
        ['./video/video1.mp4', './images/profile_img.jpg', 'zineb', 'Lorem ipsum dolor sit amet, consectetur adipisicing elit.Officiis...', 'nameOfMusic', 'casablanca', '55.9K', '555'],
        ['./video/video2.mp4', 'https://i.ibb.co/3S1hjKR/account1.jpg', 'ikram', 'Lorem ipsum dolor sit amet, consectetur adipisicing elit.Officiis...', 'nameOfMusic', 'oujda', '35.9K', '75'],
        // Add more reels here
    ];

    if (!reelsContainer) return;

    reels_data.forEach((reelData, index) => {
        const reelDiv = document.createElement('div');
        reelDiv.classList.add("reel");
        // Add ID only to the first reel for initial autoplay, or manage playback via scroll
        if (index === 0) {
            reelDiv.id = "video_play"; // For initial autoplay
        }

        reelDiv.innerHTML = `
            <div class="video">
                <video src="${reelData[0]}" loop preload="metadata">
                </video>
                <div class="content">
                    <div class="sound">
                        <img class="volume-up" src="./images/volume-up.png" alt="volume up">
                        <img class="volume-mute hide_img" src="./images/volume-mute.png" alt="volume mute">
                    </div>
                    <div class="play">
                        <img src="./images/play-button-arrowhead.png" alt="play">
                    </div>
                    <div class="info">
                        <div class="profile">
                            <h4><a href="/Profile/Details?username=${reelData[2]}">
                                    <img src="${reelData[1]}" alt="Profile">
                                    ${escapeHtml(reelData[2])}
                                </a></h4>
                            <span>.</span>
                            <button class="follow_text">Follow</button>
                        </div>
                        <div class="desc">
                            <p>${escapeHtml(reelData[3])} <span class="show_text">more</span></p>
                            <div class="more">
                                <div class="music">
                                    <img src="./images/music.png" alt="music">
                                    <span>${escapeHtml(reelData[4])}</span>
                                </div>
                                <div class="position">
                                    <img src="./images/map.png" alt="location">
                                    <span>${escapeHtml(reelData[5])}</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="likes">
                <div class="like" data-post-id="${index}"> {/* Use actual postId if available */}
                    <img class="not_loved" src="./images/love.png" alt="like">
                    <img class="loved hide_img" src="./images/heart.png" alt="liked">
                    <p> ${escapeHtml(reelData[6])}</p>
                </div>
                <div class="messsage">
                    <button type="button" class="btn" data-bs-toggle="modal" data-bs-target="#message_modal">
                        <img src="./images/bubble-chat.png" alt="comment">
                        <p class="m-0">${escapeHtml(reelData[7])}</p>
                    </button>
                </div>
                <div class="send">
                    <button type="button" class="btn" data-bs-toggle="modal" data-bs-target="#send_message_modal">
                        <img src="./images/send.png" alt="send">
                    </button>
                </div>
                <div class="save not_saved" data-post-id="${index}"> {/* Use actual postId */}
                    <img class="hide saved" src="./images/save_black.png" alt="saved">
                    <img class="not_saved" src="./images/save-instagram.png" alt="save">
                </div>
                <div class="more">
                    <img src="./images/show_more.png" alt="more">
                </div>
                <div class="profile">
                    <img src="${reelData[1]}" alt="profile">
                </div>
            </div>
        `;
        reelsContainer.appendChild(reelDiv);
    });
    videos = reelsContainer.querySelectorAll("video");
    setupReelInteractions();
}

function setupReelInteractions() {
    if (!reelsContainer) return;

    let currentPlayingVideo = null;

    // Click to play/pause
    reelsContainer.addEventListener("click", function (event) {
        const videoWrapper = event.target.closest(".reel .video");
        if (!videoWrapper) return;

        const video = videoWrapper.querySelector("video");
        const playIcon = videoWrapper.querySelector(".play img");
        if (!video || !playIcon) return;

        if (video.paused || video.ended) {
            video.play();
            playIcon.classList.add("hide_img");
        } else {
            video.pause();
            playIcon.classList.remove("hide_img");
        }
    });

    // Mute/Unmute button
    reelsContainer.addEventListener("click", function (event) {
        const muteBtnWrapper = event.target.closest(".sound");
        if (!muteBtnWrapper) return;

        const reelVideo = muteBtnWrapper.closest(".video").querySelector("video");
        const volumeUp = muteBtnWrapper.querySelector(".volume-up");
        const volumeMute = muteBtnWrapper.querySelector(".volume-mute");

        if (!reelVideo || !volumeUp || !volumeMute) return;

        reelVideo.muted = !reelVideo.muted;
        volumeUp.classList.toggle("hide_img", reelVideo.muted);
        volumeMute.classList.toggle("display", reelVideo.muted);
    });

    // Follow button text change
    reelsContainer.addEventListener("click", function (event) {
        const followBtn = event.target.closest(".follow_text");
        if (!followBtn) return;

        followBtn.classList.toggle("following");
        followBtn.textContent = followBtn.classList.contains("following") ? "Following" : "Follow";
        followBtn.style.backgroundColor = followBtn.classList.contains("following") ? "rgb(142, 142, 142)" : "rgb(0, 149, 246)";
        followBtn.style.color = followBtn.classList.contains("following") ? "black" : "white";
    });

    // Scroll playback control
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            const video = entry.target.querySelector("video");
            const playIcon = entry.target.querySelector(".play img");
            if (!video || !playIcon) return;

            if (entry.isIntersecting && video.readyState >= 2) { // Ensure video metadata is loaded
                // Play video if it's not muted or if user interaction is assumed
                if (!currentReelIndex || entry.target.id === "video_play") { // Play first or current targeted reel
                    video.play().catch(e => console.log("Autoplay failed:", e));
                    playIcon.classList.add("hide_img"); // Hide play icon when playing
                    currentPlayingVideo = video; // Track the currently playing video
                }
            } else {
                video.pause();
                playIcon.classList.remove("hide_img"); // Show play icon when paused
            }
        });
    }, { threshold: 0.7 }); // Adjust threshold as needed

    // Observe each reel
    document.querySelectorAll(".reel").forEach(reel => {
        observer.observe(reel);
    });
}


/* =========================================================
   SEARCH AND NOTIFICATION PANEL HANDLING
========================================================= */
document.addEventListener("click", function (event) {
    // Search
    const searchInput = document.getElementById("search");
    const searchIcon = document.getElementById("search_icon");
    if (event.target === searchIcon || searchIcon.contains(event.target)) {
        searchInput.classList.toggle("show");
    } else if (searchInput && searchInput.classList.contains("show") && !searchInput.contains(event.target) && event.target !== searchIcon) {
        // Close search if clicking outside
        // searchInput.classList.remove("show"); // Uncomment if you want it to close automatically
    }

    // Notifications
    const notificationPanel = document.getElementById("notification");
    const notificationIcons = document.querySelectorAll(".notification_icon");

    notificationIcons.forEach(icon => {
        if (event.target === icon || icon.contains(event.target)) {
            notificationPanel.classList.toggle("show");
        } else if (notificationPanel && notificationPanel.classList.contains("show") && !notificationPanel.contains(event.target) && !Array.from(notificationIcons).some(ni => ni.contains(event.target))) {
            // Close notification panel if clicking outside
            // notificationPanel.classList.remove("show"); // Uncomment if you want it to close automatically
        }
    });
});

// Function to load notification count (if you have an API endpoint)
async function loadNotificationCount() {
    const badge = document.querySelector(".notification-count");
    if (!badge) return;

    try {
        // Replace with your actual API endpoint
        const data = await getFetch("/Notifications/Count");
        if (data && typeof data.count === "number") {
            const count = data.count;
            badge.textContent = count > 99 ? "99+" : count.toString();
            badge.style.display = count > 0 ? "inline-flex" : "none";
        } else {
            badge.style.display = "none";
        }
    } catch (err) {
        console.error("Notification count error:", err);
        badge.style.display = "none";
    }
}

/* =========================================================
   UPLOAD POST HANDLING
========================================================= */
(function setupUploader() {
    const uploadForm = document.getElementById('upload-form');
    const imageFileInput = document.getElementById('image-upload');
    const imageContainer = document.getElementById('image-container');
    const imageDescriptionInput = document.getElementById('image_description'); // Assuming this is the text input for description
    const nextBtnPost = document.querySelector(".next_btn_post");
    const shareBtnPost = document.querySelector(".share_btn_post");
    const titleCreate = document.querySelector(".title_create");
    const modalDialog = document.querySelector("#create_modal .modal-dialog");
    const img_p_container = document.querySelector('.img_p'); // For the final cropped image preview

    let currentImageUrl = null; // To store the URL of the uploaded image

    if (!uploadForm) return;

    // Handle file selection and initial preview
    imageFileInput.addEventListener('change', function (event) {
        const file = event.target.files && event.target.files[0];
        if (!file) {
            // Reset if no file selected
            if (imageContainer) imageContainer.innerHTML = '';
            if (imageDescriptionInput) imageDescriptionInput.classList.add('hide_img');
            if (nextBtnPost) {
                nextBtnPost.classList.remove("share_btn_post", "next_btn_post"); // Clear classes
                nextBtnPost.in
=======

/***************Post**************************/
const posts = document.querySelector(".posts");
const post_data = [
  ['https://i.ibb.co/3S1hjKR/account1.jpg','zineb',45,'https://i.ibb.co/Jqh3rHv/img1.jpg',150,'Lorem ipsum dolor sit amet, consectetur adipisicing elit. Minima accusantium aperiam quod non minus cumque, recusandae hic soluta harum aut nulla... ',2],
  ['https://i.ibb.co/8x4Hqdw/account2.jpg','ikram',15,'https://i.ibb.co/2ZxBFVp/img2.jpg',150,'Lorem ipsum dolor sit amet, consectetur adipisicing elit. Minima accusantium aperiam quod non minus cumque, recusandae hic soluta harum aut nulla... ',2],
  ['https://i.ibb.co/CWbynB2/account3-1.jpg','amina',5,'https://i.ibb.co/5vQt677/img3.jpg',350,'Lorem ipsum dolor sit amet, consectetur adipisicing elit. Minima accusantium aperiam quod non minus cumque, recusandae hic soluta harum aut nulla... ',2],
  ['https://i.ibb.co/19R19st/account4.jpg','amal',15,'https://i.ibb.co/FVVxR6x/img.jpg',150,'Lorem ipsum dolor sit amet, consectetur adipisicing elit. Minima accusantium aperiam quod non minus cumque, recusandae hic soluta harum aut nulla... ',2],
  ['https://i.ibb.co/x68ZFKP/account6.jpg','amine',15,'https://i.ibb.co/r7xBR56/img5.jpg',150,'Lorem ipsum dolor sit amet, consectetur adipisicing elit. Minima accusantium aperiam quod non minus cumque, recusandae hic soluta harum aut nulla... ',2],
]

if(posts)
  for (var i = 0; i < post_data.length; i++) {
    const post_div = document.createElement('div')
    post_div.classList.add("post");
    post_div.innerHTML = `
    <div class="info">
      <div class="person">
          <img src="${post_data[i][0]}">
          <a href="#">${post_data[i][1]}</a>
          <span class="circle">.</span>
          <span>${post_data[i][2]}m</span>
      </div>
      <div class="more">
          <img src="./images/show_more.png" alt="show more">
      </div>
    </div>
    <div class="image">
      <img src="${post_data[i][3]}" >
    </div>
    <div class="desc">
      <div class="icons">
          <div class="icon_left d-flex">
              <div class="like">
                  <img class="not_loved" src="./images/love.png" >
                  <img class="loved" src="./images/heart.png" >
              </div>
              <div class="chat">
                  <button type="button" class="btn p-0" data-bs-toggle="modal"
                      data-bs-target="#message_modal">
                      <img src="./images/bubble-chat.png" >
                  </button>
              </div>
              <div class="send">
                  <button type="button" class="btn p-0" data-bs-toggle="modal"
                      data-bs-target="#send_message_modal">
                      <img src="./images/send.png" >
                  </button>
              </div>
          </div>
          <div class="save not_saved">
              <img class="hide saved" src="./images/save_black.png" >
              <img class="not_saved" src="./images/save-instagram.png" >
          </div>
      </div>
      <div class="liked">
          <a class="bold" href="#">${post_data[i][4]} likes</a>
      </div>
      <div class="post_desc">
          <p>
              <a class="bold" href="#">${post_data[i][1]}</a>
              ${post_data[i][5]}
          </p>
          <p><a class="gray" href="#">View all ${post_data[i][6]} comments</a></p>
          <input type="text" placeholder="Add a comments...">
      </div>
    </div>
      `;
    posts.appendChild(post_div);
  }

/***************explore**********/
const explore_date = [
  ['https://i.ibb.co/Jqh3rHv/img1.jpg',1500,400],
  ['https://i.ibb.co/2ZxBFVp/img2.jpg',400,200],
  ['https://i.ibb.co/5vQt677/img3.jpg',700,20],
  ['https://i.ibb.co/FVVxR6x/img.jpg',150,80],
  ['https://i.ibb.co/CWbynB2/account3-1.jpg',10,5],
  ['https://i.ibb.co/z41bG1y/img6.jpg',100,57],
  ['https://i.ibb.co/vkXPdxN/account7.jpg',100,57],
  ['https://i.ibb.co/7R0Vzp3/account8.jpg',100,57],
  ['https://i.ibb.co/gvrfhjL/account9.jpg',100,57],
  ['https://i.ibb.co/j8L7FPY/account10.jpg',100,57],
  ['https://i.ibb.co/JcXRPht/account11.jpg',100,57],
  ['https://i.ibb.co/6WvdZS9/account12.jpg',100,57],
  ['https://i.ibb.co/pJ8thst/account13.jpg',100,57],
  ['https://i.ibb.co/4M3W996/account14.jpg',100,57],
  ['https://i.ibb.co/3S1hjKR/account1.jpg',100,57],
]
const explores = document.querySelector('.explore_container');

if(explores)
for (var i = 0; i < explore_date.length;i++) {
  const explore_1_div = document.createElement('div')
  explore_1_div.classList.add("items_4")
  explore_1_div.innerHTML = `
  <div class="item">
      <img class="img-fluid" src="${explore_date[i][0]}" >
      <div class="bg"
        <div class="info">
          <div class="likes">
              <img src="./images/heart_white.png" >
              <span>${explore_date[i][1]}</span>
          </div>
          <div class="comments">
              <img src="./images/message.png" >
              <span>${explore_date[i++][2]}</span>
          </div>
        </div>
      </div>
  </div>
  <div class="item">
      <img class="img-fluid" src="${explore_date[i][0]}" >
      <div class="bg"
        <div class="info">
          <div class="likes">
              <img src="./images/heart_white.png" >
              <span>${explore_date[i][1]}</span>
          </div>
          <div class="comments">
              <img src="./images/message.png" >
              <span>${explore_date[i++][2]}</span>
          </div>
        </div>
      </div>
  </div>
  <div class="item">
      <img class="img-fluid" src="${explore_date[i][0]}" >
      <div class="bg"
        <div class="info">
          <div class="likes">
              <img src="./images/heart_white.png" >
              <span>${explore_date[i][1]}</span>
          </div>
          <div class="comments">
              <img src="./images/message.png" >
              <span>${explore_date[i++][2]}</span>
          </div>
        </div>
      </div>
  </div>
  <div class="item">
      <img class="img-fluid" src="${explore_date[i][0]}" >
      <div class="bg"
        <div class="info">
          <div class="likes">
              <img src="./images/heart_white.png" >
              <span>${explore_date[i][1]}</span>
          </div>
          <div class="comments">
              <img src="./images/message.png" >
              <span>${explore_date[i++][2]}</span>
          </div>
        </div>
      </div>
  </div>
</div>
  `;
  explores.appendChild(explore_1_div);

  const explore_2_div = document.createElement('div');
  explore_2_div.classList.add("item1");
  explore_2_div.innerHTML = `
  <div class="item">
  <img class="img-fluid" src="${explore_date[i][0]}" >
  <div class="bg"
    <div class="info">
      <div class="likes">
          <img src="./images/heart_white.png" >
          <span>${explore_date[i][1]}</span>
      </div>
      <div class="comments">
          <img src="./images/message.png" >
          <span>${explore_date[i][2]}</span>
      </div>
    </div>
  </div>
</div>
  `;
  explores.appendChild(explore_2_div);
}

/*****************Reels********************/
const reels_data = [
  ['./video/video1.mp4',
  './images/profile_img.jpg',
  'zineb',
  'Lorem ipsum dolor sit amet, consectetur adipisicing elit.Officiis...',
  'nameOfMusic',
  'casablanca',
  '55.9K',
  '555',
  ],
  ['./video/video2.mp4',
  'https://i.ibb.co/3S1hjKR/account1.jpg',
  'ikram',
  'Lorem ipsum dolor sit amet, consectetur adipisicing elit.Officiis...',
  'nameOfMusic',
  'oujda',
  '35.9K',
  '75',
  ],
  ['./video/video3.mp4',
  'https://i.ibb.co/8x4Hqdw/account2.jpg',
  'oumnia',
  'Lorem ipsum dolor sit amet, consectetur adipisicing elit.Officiis...',
  'nameOfMusic',
  'rabat',
  '10.5K',
  '155',
  ],
  ['./video/video4.mp4',
  'https://i.ibb.co/CWbynB2/account3-1.jpg',
  'Safae',
  'Lorem ipsum dolor sit amet, consectetur adipisicing elit.Officiis...',
  'nameOfMusic',
  'Nador',
  '705.9K',
  '750',
  ],


]
const reels_container = document.querySelector(".reels");

if(reels_container)
for(let i=0;i<reels_data.length;i++){
    console.log(i)
    const reel_div = document.createElement('div');
    reel_div.classList.add("reel");
    if(i==0){
      reel_div.setAttribute("id",'video_play');
      reel_div.innerHTML = `<div class="video">
    <video src="${reels_data[i][0]}" autoplay loop>
    </video>
    <div class="content">
        <div class="sound">
            <img class="volume-up" src="./images/volume-up.png" >
            <img class="volume-mute" src="./images/volume-mute.png" >
        </div>
        <div class="play">
            <img src="./images/play-button-arrowhead.png" >
        </div>
        <div class="info">
            <div class="profile">
                <h4><a href="#">
                        <img src="${reels_data[i][1]}" >
                        ${reels_data[i][2]}
                    </a></h4>
                <span>.</span>
                <button class="follow_text">Follow</button>
            </div>
            <div class="desc">
                <p>${reels_data[i][3]} <span class="show_text">more</span>
                </p>
                <div class="more">
                    <div class="music">
                        <img src="./images/music.png" >
                        <span>${reels_data[i][4]}</span>
                    </div>
                    <div class="position">
                        <img src="./images/map.png" >
                        <span>${reels_data[i][5]}</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<div class="likes">
    <div class="like">
        <img class="not_loved" src="./images/love.png" >
        <img class="loved" src="./images/heart.png" >
        <p> ${reels_data[i][6]}</p>
    </div>
    <div class="messsage">
        <button type="button" class="btn" data-bs-toggle="modal" data-bs-target="#message_modal">
            <img src="./images/bubble-chat.png" >
            <p class="m-0">${reels_data[i][7]}</p>
        </button>
    </div>
    <div class="send">
        <button type="button" class="btn" data-bs-toggle="modal" data-bs-target="#send_message_modal">
            <img src="./images/send.png" >
        </button>
    </div>
    <div class="save not_saved">
        <img class="hide saved" src="./images/save_black.png" >
        <img class="not_saved" src="./images/save-instagram.png" >
    </div>
    <div class="more">
        <img src="./images/show_more.png" >
    </div>
    <div class="profile">
        <img src="${reels_data[i][1]}" >
    </div>
</div>`;
    }else{
        reel_div.innerHTML = `<div class="video">
      <video src="${reels_data[i][0]}" loop>
      </video>
      <div class="content">
          <div class="sound">
              <img class="volume-up" src="./images/volume-up.png" >
              <img class="volume-mute" src="./images/volume-mute.png" >
          </div>
          <div class="play">
              <img src="./images/play-button-arrowhead.png" >
          </div>
          <div class="info">
              <div class="profile">
                  <h4><a href="#">
                          <img src="${reels_data[i][1]}" >
                          ${reels_data[i][2]}
                      </a></h4>
                  <span>.</span>
                  <button class="follow_text">Follow</button>
              </div>
              <div class="desc">
                  <p>${reels_data[i][3]} <span class="show_text">more</span>
                  </p>
                  <div class="more">
                      <div class="music">
                          <img src="./images/music.png" >
                          <span>${reels_data[i][4]}</span>
                      </div>
                      <div class="position">
                          <img src="./images/map.png" >
                          <span>${reels_data[i][5]}</span>
                      </div>
                  </div>
              </div>
          </div>
      </div>
  </div>
  <div class="likes">
      <div class="like">
          <img class="not_loved" src="./images/love.png" >
          <img class="loved" src="./images/heart.png" >
          <p> ${reels_data[i][6]}</p>
      </div>
      <div class="messsage">
          <button type="button" class="btn" data-bs-toggle="modal" data-bs-target="#message_modal">
              <img src="./images/bubble-chat.png" >
              <p class="m-0">${reels_data[i][7]}</p>
          </button>
      </div>
      <div class="send">
          <button type="button" class="btn" data-bs-toggle="modal" data-bs-target="#send_message_modal">
              <img src="./images/send.png" >
          </button>
      </div>
      <div class="save not_saved">
          <img class="hide saved" src="./images/save_black.png" >
          <img class="not_saved" src="./images/save-instagram.png" >
      </div>
      <div class="more">
          <img src="./images/show_more.png" >
      </div>
      <div class="profile">
          <img src="${reels_data[i][1]}" >
      </div>
  </div>`;
    }
    
    reels_container.appendChild(reel_div);
}

/**************************video**************************/
//play video onscroll
const videos = document.querySelectorAll("video");
const reels = document.querySelector(".reels");
window.addEventListener("scroll", function() {
  const scrollPosition = window.scrollY + window.innerHeight;
  videos.forEach((video,index)=> {
    reels.children[index].removeAttribute("id");
    const videoPosition = video.getBoundingClientRect().top + video.offsetHeight / 2;
    if (scrollPosition > videoPosition && videoPosition>0 && videoPosition<= video.offsetHeight) {
      video.play();
      reels.children[index].setAttribute("id", "video_play");
    } else {
      video.pause();
    }
  });
});

//play && pause && mute video
let video_container = document.querySelectorAll(".video");
video_container.forEach( function(item){
  let video = item.children[0];
  //if the user click on the video pause it 
  let button_play = item.children[1].children[1];
  item.addEventListener("click", function(){
    if(button_play.classList.contains("opac_1")){
      video.play();
    }else{
      video.pause();
    }
    button_play.classList.toggle("opac_1");
  });
  //if the user click the mute btn make the video mute
  let mute_btn = item.children[1].children[0];
  let volum_up = mute_btn.children[0];
  let volum_mute = mute_btn.children[1];
  mute_btn.addEventListener("click", function(e){
    e.stopPropagation();
    if(!video.muted){
      video.muted = true;
      volum_up.classList.add("hide_img");
      volum_mute.classList.add("display");
    }else{
      video.muted=false;
      volum_up.classList.remove("hide_img");
      volum_mute.classList.remove("display");
    }
  });
  //change the text follow ==> following and the opposite
  let follow = item.children[1].children[2].children[0].children[2];
  follow.addEventListener("click", function(e){
    e.stopPropagation();
    follow.classList.toggle("following");
    if(follow.classList.contains("following")){
      follow.innerHTML= "Following";
    }else{
      follow.innerHTML= "Follow";
    }
    
  });
});

/**************************search+notif-section **************************/
//search section notif
let search = document.getElementById("search");
let search_icon = document.getElementById("search_icon");
search_icon.addEventListener("click", function(){
  search.classList.toggle("show");
});

let notification = document.getElementById("notification");
let notification_icon = document.querySelectorAll(".notification_icon");
notification_icon.forEach( (notif)=>{
  notif.addEventListener('click',function(){
    notification.classList.toggle("show");
  })
} 
)


/**************************icons+text change **************************/
//change the icon when the user click on it

//love btn
let love_icons = document.querySelectorAll(".like");
love_icons.forEach(function(icon){
  icon.addEventListener("click",function(){
      let not_loved = icon.children[0];
      let loved = icon.children[1];
      icon.classList.toggle("love");
      not_loved.classList.toggle("hide_img");
      loved.classList.toggle("display");
  })
});

//save btn
let save_icon = document.querySelectorAll(".save");
save_icon.forEach(function(save){
  save.addEventListener("click",function(){
    let not_save = save.children[1];
    let saved = save.children[0];
    not_save.classList.toggle("hide");
    saved.classList.toggle("hide");

})
})

//notification follow 
let not_follow = document.querySelectorAll("#notification .notif.follow_notif")
not_follow.forEach(item=>{
  let follow = item.children[0].children[1].children[0];
  follow.addEventListener("click", function(e){
    e.stopPropagation();
    follow.classList.toggle("following");
    if(follow.classList.contains("following")){
      follow.innerHTML= "Following";
      follow.style.backgroundColor = 'rgb(142, 142, 142)';
      follow.style.color = "black";
    }else{
      follow.innerHTML= "Follow";
      follow.style.backgroundColor = 'rgb(0, 149, 246)';
      follow.style.color = "white";
    }
    
  });
})

/**************************comments **************************/

//comments
let replay_com = document.querySelector(".comments .responses");
let show_replay = document.querySelector(".comments .see_comment");
let hide_com = document.querySelector(".comments .see_comment .hide_com");
let show_com = document.querySelector(".comments .see_comment .show_c");
if(replay_com){
  replay_com.classList.add("hide");
  hide_com.classList.add("hide");
  show_replay.addEventListener("click",function(){
    replay_com.classList.toggle("hide");
    show_com.classList.toggle("hide");
    hide_com.classList.toggle("hide");
  });
}


/*************emojie*************** */
$(document).ready(function() {
	$("#emoji").emojioneArea({
  	pickerPosition: "top",
    tonesStyle: "radio"
  });
});

$(document).ready(function() {
	$("#emoji_create").emojioneArea({
  	pickerPosition: "bottom",
    tonesStyle: "radio"
  });
});

$(document).ready(function() {
	$("#emoji_comment").emojioneArea({
  	pickerPosition: "bottom",
    tonesStyle: "radio"
  });
});

/**********Upload post*************/
const form = document.getElementById('upload-form');
const img_container = document.querySelector("#image-container");

form.addEventListener('change', handleSubmit);

let img_url;
//add the image post
function handleSubmit(event) {
    event.preventDefault();
    if(img_container.classList.contains('hide_img')){
        img_container.classList.remove('hide_img');
        const imageFile = document.getElementById('image-upload').files[0];
        const imageURL = URL.createObjectURL(imageFile);
        const image = document.createElement('img');
        image.src = imageURL;
        img_url = imageURL;
        const imageContainer = document.getElementById('image-container');
        imageContainer.appendChild(image);
        const next_btn_post = document.querySelector(".next_btn_post");
        const title_create = document.querySelector(".title_create");
        next_btn_post.innerHTML = 'Next';
        title_create.innerHTML = 'Crop';
    }
}

/////button submit
const next_btn_post = document.querySelector(".next_btn_post");
next_btn_post.addEventListener('click',handleNext);
//add a description + click btn to share post
function handleNext(){
    if(image_description.classList.contains('hide_img')){
        const next_btn_post = document.querySelector(".next_btn_post");
        const title_create = document.querySelector(".title_create");
        const image_description = document.querySelector("#image_description");
        const modal_dialog = document.querySelector("#create_modal .modal-dialog");
        modal_dialog.classList.add("modal_share");
        image_description.classList.remove('hide_img')
        const image = document.createElement('img');
        image.src = img_url;
        const img_p = document.querySelector('.img_p');
        img_p.appendChild(image);
        next_btn_post.classList.add("share_btn_post");
        next_btn_post.classList.remove("next_btn_post");
        next_btn_post.innerHTML = 'Share';
        title_create.innerHTML = 'Create new post';
        completed();
    }
}

//post published
function completed(){
  const share_btn_post = document.querySelector(".share_btn_post");
  const post_published = document.querySelector('.post_published');
  const modal_dialog = document.querySelector("#create_modal .modal-dialog");
  share_btn_post.addEventListener("click", function(){
    modal_dialog.classList.add("modal_complete");
      post_published.classList.remove("hide_img");
      share_btn_post.innerHTML = ""
  })
}


>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
