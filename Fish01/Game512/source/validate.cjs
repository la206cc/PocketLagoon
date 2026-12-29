const fs=require("node:fs"),v=require('gltf-validator');
(async()=>{
 const checks=[]
 for(const file of fs.readdirSync('GLB').filter(n=>n.endsWith(".glb"))){
   const {issues,info}=await v.validateBytes(new Uint8Array(fs.readFileSync("GLB/"+file)),{uri:file,maxIssues:32})
   checks.push({file,issues,triangles:info.totalTriangleCount,vertices:info.totalVertexCount})
   console.log(file,issues.numErrors,issues.numWarnings,issues.messages.map(m=>m.code).slice(0,3))
 }
 fs.writeFileSync('review/validation.json',JSON.stringify(checks,null,2))
})()
