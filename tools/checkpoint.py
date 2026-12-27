"""Lead-only, manual progress updates. No synthetic hook events."""
import sys,json,pathlib,datetime
root=pathlib.Path(__file__).resolve().parents[1]
mem=root/'.codex/memory'
book=root/'Game_Decisions.json'
b=json.loads(book.read_text())
b['contributors'].update(lead='Lead /root session 01a2b5de-693e-7cc0-9fe3-9bba462149c9',tools='/root/tools developer tools',art='/root/art Blender and lighting',world='/root/world geography, roads, streaming')
def record(topic,choice,why,alt,by,ev,status='implemented',scope='reversible_prototype'):
 b['decisions'].append(dict(id=f"NIP-{len(b['decisions'])+1:04}",topic=topic,decision=choice,rationale=why,alternatives=alt,scope=scope,status=status,proposed_by=by,decided_by=[] if status=='proposed' else ['lead'],implemented_by=by if status=='implemented' else [],resolve_with='lead' if scope=='reversible_prototype' else 'owner',evidence=ev,utc=datetime.datetime.now(datetime.timezone.utc).isoformat()))
if not b['decisions']:
 record('Continuity','Install project observers, manual lead checkpoints','No live trust observed, eight synthetic tests passed',['Live events when trusted'],['lead'],['evidence/phase0/hooks.txt','.codex/hooks.json'])
 record('Isolation','Local Windows HDRP lab and builds in Test only','Installed licensed editor and bundled pipeline, no existing project',['6000.3.10f1','6000.3.20f1'],['lead'],['Reports/Protocol.md','Test/Packages/manifest.json'])
 record('Ownership','Parallelize independent lab modules, sole editor integrator','Avoid scene and package races',['serial build','shared scene editing'],['lead'],['Reports/Protocol.md'])
if __name__=='__main__':
 stage,now,todo=sys.argv[1:4]
 state=json.loads((mem/'state.json').read_text())
 state.update(status=stage,progress=now,next=todo,utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),live_hooks='unconfirmed, manual persistence')
 for change in sys.argv[4:]:
  key,val=change.split('=')
  for p in state['prototypes']:
   if key=='all' or p==key:state['prototypes'][p]=val
 (mem/'state.json').write_text(json.dumps(state,indent=2)+'\n')
 (mem/'scratchpad.md').write_text('# Phase 0, test only\n'+now+'\n\nNext — '+todo+'\n\nRead Reports/Protocol.md and evidence/phase0. No promotion, Phase 1 or architecture approval. Hook trust unconfirmed. Never restart on compaction.\n',encoding='utf8')
 (mem/'tasks.md').write_text('# Work log\n- Hook inspection, installation and synthetic tests done. Live recovery unconfirmed.\n'+''.join('- '+p+' '+val+'\n' for p,val in state['prototypes'].items())+'- '+todo+'\n- Owner review pending.\n',encoding='utf8')
 (mem/'decisions.md').write_text('# D001–D091 remain in docs/DECISIONS.md. Production pending.\n'+''.join('- '+r['id']+' '+r['topic']+' ('+r['status']+') '+r['decision']+'\n' for r in b['decisions']),encoding='utf8')
 book.write_text(json.dumps(b,indent=2)+'\n')
