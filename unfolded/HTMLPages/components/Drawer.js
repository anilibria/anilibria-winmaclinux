import { ref } from '/static/vue.js'
import { getMainMenu, getUserData, refreshMainMenu } from '/static/mainmenu.js'
import { webSocketObserver, userLogout } from '/static/unfoldapi.js'

export default {
	props: ['mainMenuVisible'],
	emits: ['update:mainMenuVisible'],
	template: `
	<div class="main-menu-blackwall" @click="$emit('update:mainMenuVisible', false)" :style="{'visibility': (mainMenuVisible ? 'visible' : 'hidden')}">
		<div class="main-menu" :style="{'visibility': (mainMenuVisible ? 'visible' : 'hidden'), 'transform': (mainMenuVisible ? 'translateX(0px)': 'translateX(-300px)')}">
			<div v-if="userData && userData.name" class="main-menu-user">
				<img class="main-menu-avatar" :src="'https://anilibria.top/' + userData.avatar" />
				<span>Вы авторизованы как:<br>{{userData.name}}</span>
				<img
					src="/static/icons/mainmenu/logout.svg"
					width="30"
					height="30"
					class="clickable-element"
					@click="currentUserLogout()"
					title="Выйти из аккаунта"
				/>
			</div>
			<div class="main-menu-items">
				<div v-for="item in mainMenu" @click="openOption('/static/' + item.icon + '.html')">
					<div class="main-menu-item">
						<img width="30" height="30" :src="'/static/icons/mainmenu/' + item.icon + '.svg'" />
						<span>{{item.name}}</span>
					</div>
				</div>
			</div>
			<div class="main-menu-logo" @click="openAbout()">
				<div class="icon"></div>
				<span class="version">Aniliberty.Unfolded<br>версия 0.0.8</span>
			</div>
		</div>
	</div>
	`,
	setup(props) {
		const mainMenu = ref(getMainMenu());
		const userData = ref(getUserData());
		async function userEvent(message) {
			if (message === 'opened') {
				console.info('User completed, need refresh menu');
				await refreshAllData();
			}
		}

		function openOption(url) {
			window.location.href = url;
		}

		async function refreshAllData() {
			await refreshMainMenu();
			mainMenu.value = getMainMenu();
			userData.value = getUserData();
		}

		async function currentUserLogout() {
			await userLogout();

			await refreshAllData();
		}

		function openAbout() {
			window.location.href = '/static/about.html';
		}

		webSocketObserver().user = userEvent;

		return {
			mainMenu,
			userData,
			openOption,
			currentUserLogout,
			openAbout
		};
	}
};