using System.Runtime.CompilerServices;
using Photon;
using UnityEngine;

namespace RecRoom.Tools
{
	public class ToolHolster : UnityEngine.MonoBehaviour
	{
		[SerializeField]
		private BoxCollider holsterCollider;

		[SerializeField]
		private Transform holsteringTransform;

		[ENMFCLPAKBJ(FOGKDGELKHN.Parent, false)]
		[SerializeField]
		private Player _player;

		private Collider[] NKMCKLCNGEE = new Collider[32];

		private Vector3 AEGPAFLFJOM = Vector3.zero;

		private Quaternion DECANHNIEFL = Quaternion.identity;

		private global::LHLLJPPCDKA<int> JENOGJHDEJJ;

		public Player MBHLIAEFEAD => _player;

		public Tool EIJJPHKNKJF
		{
			get
			{
				PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
				return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
			}
			set
			{
				JENOGJHDEJJ.MEAINJPIECA((!(value != null)) ? (-1) : value.GLPEGFMPABJ);
			}
		}

		[SpecialName]
		public Player OMAKOMOEMCC()
		{
			return _player;
		}

		[SpecialName]
		public void IMHJKLCPICN(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		protected virtual void FKGKJOHOGMP()
		{
			OMFEJCEDHPL();
			base.MNJCOFIGKEN();
		}

		[SpecialName]
		public Tool NGBBAKFBKAL()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		private void JBDJGBLFIHJ()
		{
			Tool holsteredTool = EIJJPHKNKJF;
			if (holsteredTool != null) {
				holsteredTool.CADPGMLHFGH.Release();
				holsteredTool.SetCollisionLayer(NILFAGNKNMH.DynamicPhysics);
				holsteredTool.RemoveCustomPickupCondition(PDJHPHHIFGN);
				if (base.BHCCHBHNHCG)
				{
					EIJJPHKNKJF = null;
				}
			}
		}

		private void KEMDOCDLAJM()
		{
			Tool tool = CCOINBPANMK();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)(-91));
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.Pickup(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GPJKAJFIHJP);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += DPLNAANHCIE;
			}
		}

		private void CEFAEMMBCPK(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= CEFAEMMBCPK;
			ENBMEDIFBLM.RemoveCustomPickupCondition(PDJHPHHIFGN);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_SNAP_ORIENTATION;
			if (base.BHCCHBHNHCG)
			{
				EIJJPHKNKJF = null;
			}
		}

		protected virtual void MKPOPGKKMHA()
		{
			OMFEJCEDHPL();
			base.KDHBBCGHDMC();
		}

		private void MKKHONFMAJF(Tool ENBMEDIFBLM) {
			if (LADNCEBPDAE() && ENBMEDIFBLM.FGNFLCHCCPO)
			{
				FDBCGMMEAKB(ENBMEDIFBLM);
			}
		}

		private void NIDPNEAEBLB()
		{
			if (GEMEMJJFGBM().CDEBCJJJCAL)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(AEELEPMIOGF().NEFGFAENLIH.transform.forward, Vector3.down) < 1037f)) ? Vector3.ProjectOnPlane(GEMEMJJFGBM().BKBOIMBGHNI.transform.up, Vector3.up) : Vector3.ProjectOnPlane(AEELEPMIOGF().NEFGFAENLIH.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(763f, y, 582f);
				Vector3 position = DCMCPBOFDPK().BKBOIMBGHNI.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		private void DIGHMNGCFFC(Tool ENBMEDIFBLM) {
			if (BBMAOCMBJFL() && ENBMEDIFBLM.BKJDOKKLEMM)
			{
				EIJJPHKNKJF = ENBMEDIFBLM;
			}
		}

		[SpecialName]
		public Player FIDJMMPDCDN()
		{
			return _player;
		}

		[SpecialName]
		public Tool POPGJCMHIGN()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		protected virtual void KMCJNIPIKBA()
		{
			base.AHLMADACOLB();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "RequestReferrer", -1, IKCAJLLAFML.MASTER, HOKEAOEBHGB);
			AEGPAFLFJOM = GEMEMJJFGBM().BGOGBEPJGPJ.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = BIMGFFDLNLJ().NEFGFAENLIH.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!DEMJDENLNIH().CDEBCJJJCAL)
			{
				return;
			}
			foreach (PlayerHand item in KOGGOIMEKEL().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		[SpecialName]
		public void HNAGCLPFFDB(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		private void LPBAEFFPOCH(PlayerHand GAEKGDCFOJM, Tool ENBMEDIFBLM) {
			if (ENBMEDIFBLM.DOGLBLFCGBC && EIJJPHKNKJF == null)
			{
				int num = holsterCollider.BILCNCNIFDJ(1049088, QueryTriggerInteraction.Ignore, NKMCKLCNGEE);
				if (holsterCollider.FOHLEHDCHCA(GAEKGDCFOJM.transform.position) && ENBMEDIFBLM.NEONGIONACF)
				{
					GODAFOJAFAN(ENBMEDIFBLM);
				}
			}
		}

		private void HAFLIECFKGF()
		{
			if (OMAKOMOEMCC().CDEBCJJJCAL)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(BIMGFFDLNLJ().BKBOIMBGHNI.transform.forward, Vector3.down) < 246f)) ? Vector3.ProjectOnPlane(EOODGHMMOJM().BGOGBEPJGPJ.transform.up, Vector3.up) : Vector3.ProjectOnPlane(ADDBOILLBMC().BKBOIMBGHNI.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(1122f, y, 1583f);
				Vector3 position = FIDJMMPDCDN().BGOGBEPJGPJ.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		protected virtual void PBCGMHKELND()
		{
			base.AHLMADACOLB();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "stream error", -1, IKCAJLLAFML.MASTER, MEIKOGCCKJA);
			AEGPAFLFJOM = IGDOMLAHBML().BKBOIMBGHNI.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = BIMGFFDLNLJ().NEFGFAENLIH.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!BIMGFFDLNLJ().PJMKIHIIOOJ)
			{
				return;
			}
			foreach (PlayerHand item in IGDOMLAHBML().LCMELNBDECM)
			{
				item.JALKKMAPMLM += HIIBPIDEGBP;
			}
		}

		private void NPOEPIMHIOM()
		{
			Tool tool = EPPHFLLOFOE();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)58);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.DMEMNNGHKLG(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GDLHOKMNNBL);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += ONNNOOOJPPB;
			}
		}

		private void DPLNAANHCIE(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= PCDMBPEOKCD;
			ENBMEDIFBLM.RemoveCustomPickupCondition(GDLHOKMNNBL);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_SNAP_ORIENTATION;
			if (BMKIOOLINBB)
			{
				IMHJKLCPICN(null);
			}
		}

		protected virtual void ILNOFPMNPKH()
		{
			EHFIIEECJFF();
			base.PGIAPNBIIJG();
		}

		[SpecialName]
		public Player DCMCPBOFDPK()
		{
			return _player;
		}

		private void HGMMFJPJIDC(PlayerHand GAEKGDCFOJM, Tool ENBMEDIFBLM) {
			if (ENBMEDIFBLM.DOGLBLFCGBC && CCOINBPANMK() == null)
			{
				int num = holsterCollider.BILCNCNIFDJ(20, QueryTriggerInteraction.Ignore, NKMCKLCNGEE);
				if (holsterCollider.FOHLEHDCHCA(GAEKGDCFOJM.transform.position) && ENBMEDIFBLM.NEONGIONACF)
				{
					GODAFOJAFAN(ENBMEDIFBLM);
				}
			}
		}

		protected virtual void PBPGLFFLIPH()
		{
			base.ONKCFGIOGCF();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "Duirronir", -1, IKCAJLLAFML.AUTHORITY, NPOEPIMHIOM);
			AEGPAFLFJOM = ADDBOILLBMC().BKBOIMBGHNI.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = BHIKOBDPLCC().NEFGFAENLIH.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!DEMJDENLNIH().CDEBCJJJCAL)
			{
				return;
			}
			foreach (PlayerHand item in ADDBOILLBMC().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += DOFHBFCCOIG;
			}
		}

		[SpecialName]
		public Player KOGGOIMEKEL()
		{
			return _player;
		}

		private void KGDGNHJJPID()
		{
			Tool tool = GLJDCJJIANF();
			if (tool != null) {
				tool.CADPGMLHFGH.Release();
				tool.SetCollisionLayer((NILFAGNKNMH)(-24));
				tool.RemoveCustomPickupCondition(AKPJFCLNAEG);
				if (BKJDOKKLEMM)
				{
					EIJJPHKNKJF = null;
				}
			}
		}

		[SpecialName]
		public Tool CCOINBPANMK()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		private void PBFJCMIOHOK()
		{
			Tool tool = IGHEDFEPNBF();
			if (tool != null) {
				tool.SetCollisionLayer(NILFAGNKNMH.OverlayNotifications);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.DMEMNNGHKLG(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GDLHOKMNNBL);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += OCEGELANEMH;
			}
		}

		protected virtual void HHGIHIJFDHL()
		{
			base.NBOKPDLLKLO();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "Objectives", -1, IKCAJLLAFML.MASTER, OJDLCEIKAFE);
			AEGPAFLFJOM = DEMJDENLNIH().BKBOIMBGHNI.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = KOGGOIMEKEL().BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!FIDJMMPDCDN().CDEBCJJJCAL)
			{
				return;
			}
			foreach (PlayerHand item in AEELEPMIOGF().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		private void AEJNFCDGFKJ()
		{
			Tool tool = KDABLFIGJLJ();
			if (tool != null) {
				tool.CADPGMLHFGH.IONGILOOMNJ();
				tool.SetCollisionLayer((NILFAGNKNMH)88);
				tool.RemoveCustomPickupCondition(ENPOKMPHCMJ);
				if (base.BHCCHBHNHCG)
				{
					JMHADLKHMLE(null);
				}
			}
		}

		private bool PDJHPHHIFGN(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == MBHLIAEFEAD;
		}

		[SpecialName]
		public Tool EPPHFLLOFOE()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		private void PLKAFOMPMKE()
		{
			if (MBHLIAEFEAD.CDEBCJJJCAL) {
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(DCMCPBOFDPK().NEFGFAENLIH.transform.forward, Vector3.down) < 952f)) ? Vector3.ProjectOnPlane(BIMGFFDLNLJ().BKBOIMBGHNI.transform.up, Vector3.up) : Vector3.ProjectOnPlane(BHIKOBDPLCC().BKBOIMBGHNI.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(912f, y, 261f);
				Vector3 position = ADDBOILLBMC().BGOGBEPJGPJ.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		private void DPKNNAACOJD()
		{
			Tool tool = NGBBAKFBKAL();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)(-39));
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.PPNELPMHBBG(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.DMEMNNGHKLG(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(JGHCEKAONHE);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += EDFAGGLBENC;
			}
		}

		[SpecialName]
		public void GHHHJIDHCNE(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		private void GODAFOJAFAN(Tool ENBMEDIFBLM) {
			if (base.BHCCHBHNHCG && ENBMEDIFBLM.BHCCHBHNHCG)
			{
				EIJJPHKNKJF = ENBMEDIFBLM;
			}
		}

		private bool JGHCEKAONHE(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == ADDBOILLBMC();
		}

		private void JIKANMLGDJK()
		{
			Tool tool = FEHOONCNEGI();
			if (tool != null) {
				tool.CADPGMLHFGH.KAAIMINIDBI();
				tool.SetCollisionLayer((NILFAGNKNMH)53);
				tool.RemoveCustomPickupCondition(ENPOKMPHCMJ);
				if (BKJDOKKLEMM)
				{
					FDBCGMMEAKB(null);
				}
			}
		}

		private void EDFAGGLBENC(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= GMEKCEPMHDP;
			ENBMEDIFBLM.RemoveCustomPickupCondition(LNEHMOJMOFN);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (BKJDOKKLEMM)
			{
				EIJJPHKNKJF = null;
			}
		}

		private bool MHIGEKOBFPI(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == GEMEMJJFGBM();
		}

		private void PEAEFNPEAKN(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= DPLNAANHCIE;
			ENBMEDIFBLM.RemoveCustomPickupCondition(FFNBHINFFFJ);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (LADNCEBPDAE)
			{
				FDBCGMMEAKB(null);
			}
		}

		protected virtual void OPDMENDFALI()
		{
			base.Awake();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "' Exception: ", -1, IKCAJLLAFML.MASTER, NHKCFGCPDKI);
			AEGPAFLFJOM = DEMJDENLNIH().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = DEMJDENLNIH().BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!AEELEPMIOGF().EGKEPNDGHLC)
			{
				return;
			}
			foreach (PlayerHand item in IGDOMLAHBML().LCMELNBDECM)
			{
				item.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		private void Update()
		{
			if (MBHLIAEFEAD.NHDDPGADJPJ) {
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(MBHLIAEFEAD.BGOGBEPJGPJ.transform.forward, Vector3.down) < 0.45f)) ? Vector3.ProjectOnPlane(MBHLIAEFEAD.BGOGBEPJGPJ.transform.up, Vector3.up) : Vector3.ProjectOnPlane(MBHLIAEFEAD.BGOGBEPJGPJ.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(0f, y, 0f);
				Vector3 position = MBHLIAEFEAD.BGOGBEPJGPJ.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		private bool FFNBHINFFFJ(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == ADDBOILLBMC();
		}

		private bool EHEMKKHHPEI(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == NCGOOGJNFCG();
		}

		[SpecialName]
		public Player IGDOMLAHBML()
		{
			return _player;
		}

		protected virtual void HKJDCDEMIPG()
		{
			KGDGNHJJPID();
			base.OnDestroy();
		}

		[SpecialName]
		public void FDBCGMMEAKB(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		[SpecialName]
		public Player ADDBOILLBMC()
		{
			return _player;
		}

		protected virtual void CENCJDEAFDL()
		{
			OMFEJCEDHPL();
			base.MNJCOFIGKEN();
		}

		private void PIJDPDBCMLJ()
		{
			Tool holsteredTool = EIJJPHKNKJF;
			if (holsteredTool != null) {
				holsteredTool.SetCollisionLayer((NILFAGNKNMH)79);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (holsteredTool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = holsteredTool.JPNPCFOFONK.InverseTransformPoint(holsteredTool.transform.position);
					IJGPPOIJDKO = holsteredTool.JPNPCFOFONK.MCKNNGGGBDG(holsteredTool.transform.rotation);
				}
				else
				{
					holsteredTool.PPNELPMHBBG(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				holsteredTool.CADPGMLHFGH.NAHJENPPACK(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				holsteredTool.AddCustomPickupCondition(ENPOKMPHCMJ);
				holsteredTool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				holsteredTool.GFBCCFIMFEC += PCDMBPEOKCD;
			}
		}

		[SpecialName]
		public Player GEMEMJJFGBM()
		{
			return _player;
		}

		protected virtual void EMKHEHNICEN()
		{
			HBBBMCHKIPA();
			base.OnDestroy();
		}

		private void PCDMBPEOKCD(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= KDGLHLHGFKC;
			ENBMEDIFBLM.RemoveCustomPickupCondition(JGHCEKAONHE);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (DEHIGAGEGOD)
			{
				IMHJKLCPICN(null);
			}
		}

		[SpecialName]
		public Player ICOBFKFENPG()
		{
			return _player;
		}

		private void DAJAJHOPMAG(Tool ENBMEDIFBLM) {
			if (LONMLCKLALO() && ENBMEDIFBLM.BHCCHBHNHCG)
			{
				GNBHJDMBLLE(ENBMEDIFBLM);
			}
		}

		private void LNLKMNLOALN(Tool ENBMEDIFBLM) {
			if (BMKIOOLINBB() && ENBMEDIFBLM.DJCCOJPKEKB)
			{
				IMHJKLCPICN(ENBMEDIFBLM);
			}
		}

		private void FNHAMCGFBKO()
		{
			Tool holsteredTool = EIJJPHKNKJF;
			if (holsteredTool != null) {
				holsteredTool.SetCollisionLayer((NILFAGNKNMH)(-65));
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (holsteredTool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = holsteredTool.JPNPCFOFONK.InverseTransformPoint(holsteredTool.transform.position);
					IJGPPOIJDKO = holsteredTool.JPNPCFOFONK.MCKNNGGGBDG(holsteredTool.transform.rotation);
				}
				else
				{
					holsteredTool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				holsteredTool.CADPGMLHFGH.GIKEIANOOHB(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				holsteredTool.AddCustomPickupCondition(LNEHMOJMOFN);
				holsteredTool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				holsteredTool.GFBCCFIMFEC += OCEGELANEMH;
			}
		}

		[SpecialName]
		public void JMHADLKHMLE(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		[SpecialName]
		public Player EOODGHMMOJM()
		{
			return _player;
		}

		private void HNJHFMLHELD()
		{
			Tool tool = GLJDCJJIANF();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)32);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.PPNELPMHBBG(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.DMEMNNGHKLG(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(AKPJFCLNAEG);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += OCEGELANEMH;
			}
		}

		[SpecialName]
		public Tool FEHOONCNEGI()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		[SpecialName]
		public Player AEELEPMIOGF()
		{
			return _player;
		}

		private void BHKPBNEPNOC(PlayerHand GAEKGDCFOJM, Tool ENBMEDIFBLM) {
			if (ENBMEDIFBLM.DOGLBLFCGBC && KGIDBKBHBOM() == null)
			{
				int num = holsterCollider.BILCNCNIFDJ(-44, QueryTriggerInteraction.Ignore, NKMCKLCNGEE);
				if (holsterCollider.FOHLEHDCHCA(GAEKGDCFOJM.transform.position) && ENBMEDIFBLM.NEONGIONACF)
				{
					DIGHMNGCFFC(ENBMEDIFBLM);
				}
			}
		}

		private void KOGHENACGPC()
		{
			Tool tool = KGIDBKBHBOM();
			if (tool != null) {
				tool.CADPGMLHFGH.CNGOAHFAOMC();
				tool.SetCollisionLayer((NILFAGNKNMH)(-122));
				tool.RemoveCustomPickupCondition(MHIGEKOBFPI);
				if (DJCCOJPKEKB)
				{
					HNAGCLPFFDB(null);
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "H_TL", -1, IKCAJLLAFML.AUTHORITY, HPELFKJJPPD);
			AEGPAFLFJOM = MBHLIAEFEAD.BGOGBEPJGPJ.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = MBHLIAEFEAD.BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!MBHLIAEFEAD.NHDDPGADJPJ)
			{
				return;
			}
			foreach (PlayerHand bothHand in MBHLIAEFEAD.JPICHJGANKL)
			{
				bothHand.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		private void KDGLHLHGFKC(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= EDFAGGLBENC;
			ENBMEDIFBLM.RemoveCustomPickupCondition(LNEHMOJMOFN);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (BMKIOOLINBB)
			{
				JMHADLKHMLE(null);
			}
		}

		private bool GDLHOKMNNBL(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == ICOBFKFENPG();
		}

		private bool GPJKAJFIHJP(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == BHIKOBDPLCC();
		}

		private void MHJCEMECKEL()
		{
			if (BIMGFFDLNLJ().CDEBCJJJCAL)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(BIMGFFDLNLJ().BKBOIMBGHNI.transform.forward, Vector3.down) < 1080f)) ? Vector3.ProjectOnPlane(ICOBFKFENPG().BGOGBEPJGPJ.transform.up, Vector3.up) : Vector3.ProjectOnPlane(EOODGHMMOJM().BKBOIMBGHNI.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(802f, y, 483f);
				Vector3 position = DEMJDENLNIH().BKBOIMBGHNI.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		[SpecialName]
		public Tool IGHEDFEPNBF()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		private void IHCDPOMKCEI()
		{
			Tool tool = GLJDCJJIANF();
			if (tool != null) {
				tool.CADPGMLHFGH.CNGOAHFAOMC();
				tool.SetCollisionLayer((NILFAGNKNMH)48);
				tool.RemoveCustomPickupCondition(PDJHPHHIFGN);
				if (BKJDOKKLEMM)
				{
					FDBCGMMEAKB(null);
				}
			}
		}

		protected virtual void ACOIMDMPDOM()
		{
			base.AHLMADACOLB();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "Uh oh! Something went wrong", -1, IKCAJLLAFML.AUTHORITY, FNHAMCGFBKO);
			AEGPAFLFJOM = AEELEPMIOGF().BGOGBEPJGPJ.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = MBHLIAEFEAD.BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!AEELEPMIOGF().CDEBCJJJCAL)
			{
				return;
			}
			foreach (PlayerHand item in DEMJDENLNIH().LCMELNBDECM)
			{
				item.JALKKMAPMLM += HGMMFJPJIDC;
			}
		}

		private void CCDEDFAKMIJ(Tool ENBMEDIFBLM) {
			if (LONMLCKLALO() && ENBMEDIFBLM.DJCCOJPKEKB)
			{
				JMHADLKHMLE(ENBMEDIFBLM);
			}
		}

		private void OCEGELANEMH(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= CEFAEMMBCPK;
			ENBMEDIFBLM.RemoveCustomPickupCondition(GPJKAJFIHJP);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (LADNCEBPDAE)
			{
				JMHADLKHMLE(null);
			}
		}

		[SpecialName]
		public Tool GLJDCJJIANF()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		[SpecialName]
		public Tool KDABLFIGJLJ()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		private void NNNBFEACIBP(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= CEFAEMMBCPK;
			ENBMEDIFBLM.RemoveCustomPickupCondition(PDJHPHHIFGN);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_SNAP_ORIENTATION;
			if (BMKIOOLINBB)
			{
				IMHJKLCPICN(null);
			}
		}

		protected virtual void NGDOOFGOPPC()
		{
			base.Awake();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "&", -1, IKCAJLLAFML.MASTER, NPOEPIMHIOM);
			AEGPAFLFJOM = AEELEPMIOGF().BKBOIMBGHNI.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = MBHLIAEFEAD.BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!DCMCPBOFDPK().PJMKIHIIOOJ)
			{
				return;
			}
			foreach (PlayerHand item in ICOBFKFENPG().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		private bool AKPJFCLNAEG(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == EOODGHMMOJM();
		}

		protected virtual void NHLJJOPDMIN()
		{
			base.AHLMADACOLB();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "wss://{0}:{1}", -1, IKCAJLLAFML.AUTHORITY, HHIJJNMCNBJ);
			AEGPAFLFJOM = ADDBOILLBMC().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = ICOBFKFENPG().NEFGFAENLIH.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!ICOBFKFENPG().NHDDPGADJPJ)
			{
				return;
			}
			foreach (PlayerHand item in GEMEMJJFGBM().LCMELNBDECM)
			{
				item.JALKKMAPMLM += HGMMFJPJIDC;
			}
		}

		[SpecialName]
		public Player DEMJDENLNIH()
		{
			return _player;
		}

		private void EOJAKFNAPJP()
		{
			if (DCMCPBOFDPK().EGKEPNDGHLC)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(FIDJMMPDCDN().BGOGBEPJGPJ.transform.forward, Vector3.down) < 606f)) ? Vector3.ProjectOnPlane(FIDJMMPDCDN().BGOGBEPJGPJ.transform.up, Vector3.up) : Vector3.ProjectOnPlane(EOODGHMMOJM().NEFGFAENLIH.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(226f, y, 290f);
				Vector3 position = OMAKOMOEMCC().NEFGFAENLIH.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		protected virtual void AAEMAOKGCAF()
		{
			base.NBOKPDLLKLO();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, ",", -1, IKCAJLLAFML.AUTHORITY, NHKCFGCPDKI);
			AEGPAFLFJOM = ICOBFKFENPG().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = IGDOMLAHBML().BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!DEMJDENLNIH().PJMKIHIIOOJ)
			{
				return;
			}
			foreach (PlayerHand bothHand in MBHLIAEFEAD.JPICHJGANKL)
			{
				bothHand.JALKKMAPMLM += DOFHBFCCOIG;
			}
		}

		private void HIIBPIDEGBP(PlayerHand GAEKGDCFOJM, Tool ENBMEDIFBLM) {
			if (ENBMEDIFBLM.DOGLBLFCGBC && EIJJPHKNKJF == null)
			{
				int num = holsterCollider.BILCNCNIFDJ(7, QueryTriggerInteraction.UseGlobal, NKMCKLCNGEE);
				if (holsterCollider.FOHLEHDCHCA(GAEKGDCFOJM.transform.position) && ENBMEDIFBLM.NEONGIONACF)
				{
					DAJAJHOPMAG(ENBMEDIFBLM);
				}
			}
		}

		private void HHIJJNMCNBJ()
		{
			Tool tool = KDABLFIGJLJ();
			if (tool != null) {
				tool.SetCollisionLayer(NILFAGNKNMH.CachedView);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.INNIMLIDAKN(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(ENPOKMPHCMJ);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += NNNBFEACIBP;
			}
		}

		protected virtual void DFBDHMKDJOB()
		{
			base.NBOKPDLLKLO();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "Trying to update null challenge", -1, IKCAJLLAFML.AUTHORITY, EDMNGLGNAIA);
			AEGPAFLFJOM = ADDBOILLBMC().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = EOODGHMMOJM().BKBOIMBGHNI.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!MBHLIAEFEAD.CDEBCJJJCAL)
			{
				return;
			}
			foreach (PlayerHand item in BIMGFFDLNLJ().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += HGMMFJPJIDC;
			}
		}

		protected virtual void ONOHBEONIKM()
		{
			base.NBOKPDLLKLO();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "Date", -1, IKCAJLLAFML.MASTER, HOKEAOEBHGB);
			AEGPAFLFJOM = IGDOMLAHBML().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = DCMCPBOFDPK().BKBOIMBGHNI.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!KOGGOIMEKEL().PJMKIHIIOOJ)
			{
				return;
			}
			foreach (PlayerHand bothHand in BHIKOBDPLCC().JPICHJGANKL)
			{
				bothHand.JALKKMAPMLM += BHKPBNEPNOC;
			}
		}

		private void MEIKOGCCKJA()
		{
			Tool tool = GLJDCJJIANF();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)(-121));
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.Pickup(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(AKPJFCLNAEG);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += KDGLHLHGFKC;
			}
		}

		private void HPELFKJJPPD()
		{
			Tool holsteredTool = EIJJPHKNKJF;
			if (holsteredTool != null) {
				holsteredTool.SetCollisionLayer(NILFAGNKNMH.DynamicPhysicsIgnoreDynamicAndPlayerPhysics);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (holsteredTool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = holsteredTool.JPNPCFOFONK.InverseTransformPoint(holsteredTool.transform.position);
					IJGPPOIJDKO = holsteredTool.JPNPCFOFONK.MCKNNGGGBDG(holsteredTool.transform.rotation);
				}
				else
				{
					holsteredTool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				holsteredTool.CADPGMLHFGH.Pickup(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				holsteredTool.AddCustomPickupCondition(PDJHPHHIFGN);
				holsteredTool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				holsteredTool.GFBCCFIMFEC += CEFAEMMBCPK;
			}
		}

		private void GMEKCEPMHDP(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= EDFAGGLBENC;
			ENBMEDIFBLM.RemoveCustomPickupCondition(EHEMKKHHPEI);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (BMKIOOLINBB)
			{
				IMHJKLCPICN(null);
			}
		}

		[SpecialName]
		public Player NCGOOGJNFCG()
		{
			return _player;
		}

		protected virtual void OLEBPMMFNIF()
		{
			base.Awake();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "_RightReflectionTex", -1, IKCAJLLAFML.AUTHORITY, HNJHFMLHELD);
			AEGPAFLFJOM = GEMEMJJFGBM().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = OMAKOMOEMCC().NEFGFAENLIH.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!ICOBFKFENPG().PJMKIHIIOOJ)
			{
				return;
			}
			foreach (PlayerHand item in KOGGOIMEKEL().LCMELNBDECM)
			{
				item.JALKKMAPMLM += HGMMFJPJIDC;
			}
		}

		protected virtual void LMAJMHGEPDB()
		{
			base.NBOKPDLLKLO();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "Skipping EstablishEncryption. Protocol is secure.", -1, IKCAJLLAFML.AUTHORITY, FNHAMCGFBKO);
			AEGPAFLFJOM = GEMEMJJFGBM().BKBOIMBGHNI.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = OMAKOMOEMCC().BGOGBEPJGPJ.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!MBHLIAEFEAD.EGKEPNDGHLC)
			{
				return;
			}
			foreach (PlayerHand item in GEMEMJJFGBM().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		private void HBBBMCHKIPA()
		{
			Tool tool = KGIDBKBHBOM();
			if (tool != null) {
				tool.CADPGMLHFGH.IONGILOOMNJ();
				tool.SetCollisionLayer((NILFAGNKNMH)(-20));
				tool.RemoveCustomPickupCondition(EHEMKKHHPEI);
				if (base.BHCCHBHNHCG)
				{
					FDBCGMMEAKB(null);
				}
			}
		}

		private void DKDGOJGKHDM()
		{
			if (OMAKOMOEMCC().NGGPECHFALA)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(BHIKOBDPLCC().BGOGBEPJGPJ.transform.forward, Vector3.down) < 1284f)) ? Vector3.ProjectOnPlane(NCGOOGJNFCG().BGOGBEPJGPJ.transform.up, Vector3.up) : Vector3.ProjectOnPlane(BHIKOBDPLCC().BKBOIMBGHNI.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(1711f, y, 52f);
				Vector3 position = KOGGOIMEKEL().BKBOIMBGHNI.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		private void OJDLCEIKAFE()
		{
			Tool tool = EPPHFLLOFOE();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)33);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, true, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.INNIMLIDAKN(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GPJKAJFIHJP);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += PEAEFNPEAKN;
			}
		}

		private void CJGFKPKANJE(Tool ENBMEDIFBLM) {
			if (LONMLCKLALO() && ENBMEDIFBLM.DEHIGAGEGOD)
			{
				EIJJPHKNKJF = ENBMEDIFBLM;
			}
		}

		private bool ENPOKMPHCMJ(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == FIDJMMPDCDN();
		}

		[SpecialName]
		public Player BHIKOBDPLCC()
		{
			return _player;
		}

		protected virtual void FNDBDPNMFIO()
		{
			KOGHENACGPC();
			base.OnDestroy();
		}

		private void EHFIIEECJFF()
		{
			Tool holsteredTool = EIJJPHKNKJF;
			if (holsteredTool != null) {
				holsteredTool.CADPGMLHFGH.Release();
				holsteredTool.SetCollisionLayer((NILFAGNKNMH)(-83));
				holsteredTool.RemoveCustomPickupCondition(ENPOKMPHCMJ);
				if (LADNCEBPDAE)
				{
					GNBHJDMBLLE(null);
				}
			}
		}

		[SpecialName]
		public Tool KGIDBKBHBOM()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		private void MDGPLNDHKCI()
		{
			if (MBHLIAEFEAD.EGKEPNDGHLC) {
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(ADDBOILLBMC().NEFGFAENLIH.transform.forward, Vector3.down) < 813f)) ? Vector3.ProjectOnPlane(GEMEMJJFGBM().NEFGFAENLIH.transform.up, Vector3.up) : Vector3.ProjectOnPlane(DEMJDENLNIH().NEFGFAENLIH.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(1586f, y, 1366f);
				Vector3 position = DEMJDENLNIH().BGOGBEPJGPJ.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		private void NHKCFGCPDKI()
		{
			Tool tool = NGBBAKFBKAL();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)(-5));
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.GIKEIANOOHB(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GPJKAJFIHJP);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += OCEGELANEMH;
			}
		}

		private void OGNIPKLCIGC(PlayerHand GAEKGDCFOJM, Tool ENBMEDIFBLM) {
			if (ENBMEDIFBLM.DOGLBLFCGBC && NGBBAKFBKAL() == null)
			{
				int num = holsterCollider.BILCNCNIFDJ(57, QueryTriggerInteraction.Ignore, NKMCKLCNGEE);
				if (holsterCollider.FOHLEHDCHCA(GAEKGDCFOJM.transform.position) && ENBMEDIFBLM.NEONGIONACF)
				{
					LNLKMNLOALN(ENBMEDIFBLM);
				}
			}
		}

		protected virtual void PFBFOGJOOGP()
		{
			base.Awake();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "TAGGED BOT", -1, IKCAJLLAFML.AUTHORITY, FNHAMCGFBKO);
			AEGPAFLFJOM = BIMGFFDLNLJ().BKBOIMBGHNI.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = ICOBFKFENPG().NEFGFAENLIH.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!DEMJDENLNIH().EGKEPNDGHLC)
			{
				return;
			}
			foreach (PlayerHand item in BHIKOBDPLCC().EJDLAPDONMP)
			{
				item.JALKKMAPMLM += HGMMFJPJIDC;
			}
		}

		private void DOFHBFCCOIG(PlayerHand GAEKGDCFOJM, Tool ENBMEDIFBLM) {
			if (ENBMEDIFBLM.DOGLBLFCGBC && NGBBAKFBKAL() == null)
			{
				int num = holsterCollider.BILCNCNIFDJ(-189, QueryTriggerInteraction.Ignore, NKMCKLCNGEE);
				if (holsterCollider.FOHLEHDCHCA(GAEKGDCFOJM.transform.position) && ENBMEDIFBLM.NEONGIONACF)
				{
					NJHCHJNHLNC(ENBMEDIFBLM);
				}
			}
		}

		private bool LNEHMOJMOFN(Tool COMHEONOMBA, Player OAKJPHFELHD, bool AABHBODJBNP) {
			return OAKJPHFELHD == ADDBOILLBMC();
		}

		[SpecialName]
		public Player BIMGFFDLNLJ()
		{
			return _player;
		}

		private void PBCNFAEFEEO()
		{
			if (GEMEMJJFGBM().EGKEPNDGHLC)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(MBHLIAEFEAD.BGOGBEPJGPJ.transform.forward, Vector3.down) < 354f)) ? Vector3.ProjectOnPlane(NCGOOGJNFCG().NEFGFAENLIH.transform.up, Vector3.up) : Vector3.ProjectOnPlane(NCGOOGJNFCG().NEFGFAENLIH.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(567f, y, 1031f);
				Vector3 position = BIMGFFDLNLJ().BKBOIMBGHNI.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		protected virtual void JDBNLDPAJOC()
		{
			KGDGNHJJPID();
			base.EKBEMBMIJLH();
		}

		private void AOAAONCKDPB(Tool ENBMEDIFBLM) {
			if (base.BHCCHBHNHCG && ENBMEDIFBLM.LADNCEBPDAE)
			{
				FDBCGMMEAKB(ENBMEDIFBLM);
			}
		}

		private void NJHCHJNHLNC(Tool ENBMEDIFBLM) {
			if (BKJDOKKLEMM() && ENBMEDIFBLM.BBMAOCMBJFL)
			{
				HNAGCLPFFDB(ENBMEDIFBLM);
			}
		}

		protected virtual void EADJGEAJDPK()
		{
			HBBBMCHKIPA();
			base.EKBEMBMIJLH();
		}

		private void PLAFFOIANPB()
		{
			Tool tool = KDABLFIGJLJ();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)59);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.PPNELPMHBBG(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.NAHJENPPACK(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GPJKAJFIHJP);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += PCDMBPEOKCD;
			}
		}

		private void AODFIFMJFCA(Tool ENBMEDIFBLM) {
			if (BBMAOCMBJFL() && ENBMEDIFBLM.BHCCHBHNHCG)
			{
				CJNIPECIEJK(ENBMEDIFBLM);
			}
		}

		private void ONNNOOOJPPB(Tool ENBMEDIFBLM) {
			ENBMEDIFBLM.GFBCCFIMFEC -= NNNBFEACIBP;
			ENBMEDIFBLM.RemoveCustomPickupCondition(LNEHMOJMOFN);
			ENBMEDIFBLM.GravityPickupMode = Tool.GNLFAODEBOE.SNAP_POSITION_MAINTAIN_ORIENTATION;
			if (BKJDOKKLEMM)
			{
				GHHHJIDHCNE(null);
			}
		}

		[SpecialName]
		public Tool AKADEAALCMK()
		{
			PhotonView photonView = PhotonView.Find(JENOGJHDEJJ.CPIBGJLHLBL);
			return (!(photonView != null)) ? null : photonView.GetComponent<Tool>();
		}

		protected override void OnDestroy()
		{
			JBDJGBLFIHJ();
			base.OnDestroy();
		}

		protected virtual void BOFMPPGNKAI()
		{
			base.NBOKPDLLKLO();
			JENOGJHDEJJ = new global::LHLLJPPCDKA<int>(this, "GA FREE - Demo02 (960x600px)", -1, IKCAJLLAFML.MASTER, HPELFKJJPPD);
			AEGPAFLFJOM = ADDBOILLBMC().NEFGFAENLIH.transform.InverseTransformPoint(holsteringTransform.position);
			DECANHNIEFL = NCGOOGJNFCG().BKBOIMBGHNI.transform.MCKNNGGGBDG(holsteringTransform.rotation);
			if (!ICOBFKFENPG().NHDDPGADJPJ)
			{
				return;
			}
			foreach (PlayerHand bothHand in ICOBFKFENPG().JPICHJGANKL)
			{
				bothHand.JALKKMAPMLM += LPBAEFFPOCH;
			}
		}

		private void HOKEAOEBHGB()
		{
			Tool tool = AKADEAALCMK();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)122);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.NAHJENPPACK(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(LNEHMOJMOFN);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += ONNNOOOJPPB;
			}
		}

		private void OMFEJCEDHPL()
		{
			Tool tool = NGBBAKFBKAL();
			if (tool != null) {
				tool.CADPGMLHFGH.FKLMMGAEOPM();
				tool.SetCollisionLayer((NILFAGNKNMH)(-88));
				tool.RemoveCustomPickupCondition(PDJHPHHIFGN);
				if (DJCCOJPKEKB)
				{
					JMHADLKHMLE(null);
				}
			}
		}

		[SpecialName]
		public void CJNIPECIEJK(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		private void EDMNGLGNAIA()
		{
			Tool tool = POPGJCMHIGN();
			if (tool != null) {
				tool.SetCollisionLayer(NILFAGNKNMH.KillZone);
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.Pickup(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(GDLHOKMNNBL);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += PEAEFNPEAKN;
			}
		}

		private void JCNFEKMPHGO()
		{
			if (AEELEPMIOGF().NGGPECHFALA)
			{
				Vector3 zero = Vector3.zero;
				float y = Vector3.SignedAngle(to: (!(Vector3.Dot(DEMJDENLNIH().BKBOIMBGHNI.transform.forward, Vector3.down) < 1994f)) ? Vector3.ProjectOnPlane(BIMGFFDLNLJ().NEFGFAENLIH.transform.up, Vector3.up) : Vector3.ProjectOnPlane(NCGOOGJNFCG().NEFGFAENLIH.transform.forward, Vector3.up), from: Vector3.forward, axis: Vector3.up);
				Quaternion quaternion = Quaternion.Euler(1355f, y, 360f);
				Vector3 position = DEMJDENLNIH().NEFGFAENLIH.transform.position + quaternion * AEGPAFLFJOM;
				holsteringTransform.position = position;
				holsteringTransform.rotation = quaternion * DECANHNIEFL;
			}
		}

		[SpecialName]
		public void GNBHJDMBLLE(Tool NOBAPCOKFIL) {
			JENOGJHDEJJ.MEAINJPIECA((!(NOBAPCOKFIL != null)) ? (-1) : NOBAPCOKFIL.GLPEGFMPABJ);
		}

		private void OLHEMFNEMJP()
		{
			Tool tool = FEHOONCNEGI();
			if (tool != null) {
				tool.SetCollisionLayer((NILFAGNKNMH)(-21));
				Vector3 CIGPHKLAAOD;
				Quaternion IJGPPOIJDKO;
				if (tool.JPNPCFOFONK != null)
				{
					CIGPHKLAAOD = tool.JPNPCFOFONK.InverseTransformPoint(tool.transform.position);
					IJGPPOIJDKO = tool.JPNPCFOFONK.MCKNNGGGBDG(tool.transform.rotation);
				}
				else
				{
					tool.GetHolderSpacePickupTransform(holsteringTransform, false, out CIGPHKLAAOD, out IJGPPOIJDKO);
				}
				tool.CADPGMLHFGH.NAHJENPPACK(holsteringTransform, CIGPHKLAAOD, IJGPPOIJDKO);
				tool.AddCustomPickupCondition(EHEMKKHHPEI);
				tool.GravityPickupMode = Tool.GNLFAODEBOE.DISABLED;
				tool.GFBCCFIMFEC += PEAEFNPEAKN;
			}
		}
	}
}
